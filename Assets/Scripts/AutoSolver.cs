using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// لاعب آلي لفيديو اللعب: يحل كل مرحلة برسم حقيقي بالتدريج (مثل الإصبع)
// كل مرحلة لها حل خاص في AutoSolutions، والباقي يستخدم الحل العام (جسور فوق الحفر + مسح الوحوش)
// ما ينضاف للعبة إلا من أدوات المحرر (التجربة والتصوير)
public partial class AutoSolver : MonoBehaviour
{
    public static int Falls;

    protected GameManager Gm => GameManager.Instance;
    protected InkDrawer Drawer { get; private set; }
    protected LevelData L => Gm.CurrentLevel;
    protected Vector3 R => Gm.Rowaida != null ? Gm.Rowaida.transform.position : Vector3.zero;

    int runningLevel = -2;
    Coroutine routine;
    bool restart;
    int lastHearts;

    void Awake()
    {
        Drawer = FindAnyObjectByType<InkDrawer>();
        Gm.Respawned += OnRespawn;
    }

    void OnRespawn(Vector3 _) => restart = true;

    void OnDestroy()
    {
        if (Gm != null) Gm.Respawned -= OnRespawn;
    }

    void Update()
    {
        if (Gm == null || Gm.CurrentLevel == null) return;
        if (Gm.Hearts < lastHearts) Falls++;
        lastHearts = Gm.Hearts;
        if (!Gm.IsPlaying || Gm.Rowaida == null) return;
        if (Gm.LevelIndex != runningLevel || restart)
        {
            restart = false;
            runningLevel = Gm.LevelIndex;
            // نوقف كل شي من المرحلة اللي قبل (حتى الأشياء اللي تشتغل جنب الحل)
            StopAllCoroutines();
            Drawer.CancelStroke();
            routine = StartCoroutine(Run(runningLevel));
        }
    }

    IEnumerator Run(int index)
    {
        yield return null;
        if (L.hazards.Exists(h => h.kind == "pencil" || h.kind == "rollinglog")) StartCoroutine(HazardJumper());
        IEnumerator solution = Solution(index) ?? Generic();
        yield return solution;
    }

    // ---------- أدوات الحل ----------

    // نرسم خط بالتدريج
    protected IEnumerator Draw(params Vector3[] pts) => DrawPath(new List<Vector3>(pts), 11f);

    protected IEnumerator DrawPath(List<Vector3> pts, float speed = 11f)
    {
        float waitEnd = Time.time + 3f;
        while (Drawer.AutoDrawing && Time.time < waitEnd) yield return null;
        if (Drawer.AutoDrawing) Drawer.CancelStroke();
        yield return Drawer.DrawAnimated(pts, speed);
    }

    protected static Vector3 P(float x, float y) => new Vector3(x, y, 0f);

    protected IEnumerator WaitX(float x)
    {
        while (R.x < x) yield return null;
    }

    protected IEnumerator Wait(float s)
    {
        float end = Time.time + s;
        while (Time.time < end) yield return null;
    }

    protected IEnumerator WaitUntil(System.Func<bool> f, float max = 30f)
    {
        float end = Time.time + max;
        while (!f() && Time.time < end) yield return null;
    }

    // دائرة/شكل مغلق
    protected IEnumerator Circle(Vector3 c, float r, int n = 20)
    {
        var pts = new List<Vector3>();
        for (int i = 0; i <= n; i++)
        {
            float a = Mathf.PI * 2f * i / n + Mathf.PI * 0.5f;
            pts.Add(c + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f));
        }
        pts.Add(pts[1]);
        yield return DrawPath(pts, 13f);
    }

    protected IEnumerator Rect(float x0, float y0, float x1, float y1)
    {
        yield return DrawPath(new List<Vector3> { P(x0, y0), P(x1, y0), P(x1, y1), P(x0, y1), P(x0, y0 + 0.05f), P(x0 + 0.2f, y0) }, 13f);
    }

    // شخبطة على وحش لين ينمسح
    protected IEnumerator Scribble(ScribbleMonster m)
    {
        int guard = 0;
        while (m != null && guard++ < 6)
        {
            Vector3 c = m.EraseCenter;
            float w = Mathf.Min(0.45f, m.EraseRadius * 0.8f);
            var zig = new List<Vector3>();
            for (int k = 0; k <= 10; k++)
                zig.Add(c + new Vector3(k % 2 == 0 ? -w : w, w - 2f * w * k / 10f, 0f));
            yield return DrawPath(zig, 16f);
            yield return Wait(0.1f);
        }
    }

    protected IEnumerator EraseMonstersNear(float fromX, float toX)
    {
        foreach (ScribbleMonster m in FindObjectsByType<ScribbleMonster>(FindObjectsSortMode.None))
        {
            if (m == null) continue;
            float x = m.transform.position.x;
            if (x > fromX && x < toX && m.transform.position.y > -3f) yield return Scribble(m);
        }
    }

    // الحفر بالترتيب: (آخر الصفحة، سطحها، أول الصفحة اللي بعدها، سطحها)
    protected List<Vector4> Gaps()
    {
        var blocks = new List<Block>(L.blocks);
        foreach (Vector3 peg in L.pegs) blocks.Add(new Block(new Vector3(peg.x, peg.y - 0.3f, 0f), new Vector3(peg.z, 0.6f, 2f)));
        blocks.Sort((a, b) => a.center.x.CompareTo(b.center.x));
        var gaps = new List<Vector4>();
        float s = L.flipped ? -1f : 1f;
        // الصفحة اللي توصل لأبعد مكان لين الحين (عشان البروزات الصغيرة داخل الصفحات ما تنحسب حفر)
        Block far = blocks[0];
        for (int i = 1; i < blocks.Count; i++)
        {
            Block b = blocks[i];
            float x0 = far.center.x + far.size.x * 0.5f, x1 = b.center.x - b.size.x * 0.5f;
            if (x1 - x0 >= 0.4f)
                gaps.Add(new Vector4(x0, far.center.y + s * far.size.y * 0.5f, x1, b.center.y + s * b.size.y * 0.5f));
            if (b.center.x + b.size.x * 0.5f > x0) far = b;
        }
        return gaps;
    }

    // جسر فوق حفرة لما تقرب رويدا
    protected IEnumerator BridgeGap(Vector4 g, float lead = 2.4f, float extra = 0.45f)
    {
        while (g.x - R.x > lead) yield return null;
        yield return EraseMonstersNear(g.x - 5f, g.z + 5f);
        if (L.colors) Drawer.SelectColor(InkColor.Black);
        float wind = Weather.Wind;
        float start = Mathf.Max(g.x - 0.35f - Mathf.Max(0f, wind) * 0.8f, R.x + 0.8f);
        float end = g.z + extra + Mathf.Max(0f, -wind) * 1.6f;
        float up = L.flipped ? -0.15f : 0.15f;
        yield return Draw(P(start, g.y + up), P(end, g.w + up));
        // لو وحش أكل الجسر قبل ما تعدي رويدا: نمسحه ونرسم الجسر مرة ثانية
        while (L.Scribbly && R.x < g.x - 0.3f && Gm.IsPlaying)
        {
            if (!RowaidaController.BridgeCovers(g.x, g.z, (g.y + g.w) * 0.5f + up))
            {
                yield return EraseMonstersNear(g.x - 5f, g.z + 5f);
                yield return Draw(P(Mathf.Max(g.x - 0.35f, R.x + 0.8f), g.y + up), P(g.z + extra, g.w + up));
            }
            yield return null;
        }
    }

    // خطوط التلميح المنقطة: نجمع المتصلة في خط واحد مرتبة من اليسار
    protected List<List<Vector3>> HintPaths(out List<Color> colors)
    {
        var paths = new List<List<Vector3>>();
        colors = new List<Color>();
        foreach (HintLine h in L.hints)
        {
            if (paths.Count > 0 && (paths[paths.Count - 1][paths[paths.Count - 1].Count - 1] - h.a).sqrMagnitude < 0.01f && colors[colors.Count - 1] == h.color)
                paths[paths.Count - 1].Add(h.b);
            else
            {
                paths.Add(new List<Vector3> { h.a, h.b });
                colors.Add(h.color);
            }
        }
        return paths;
    }

    protected void PickColor(Color c)
    {
        InkColor best = InkColor.Black;
        float bestD = float.MaxValue;
        foreach (InkColor k in System.Enum.GetValues(typeof(InkColor)))
        {
            Color o = InkColorEffect.ColorOf(k);
            float d = Mathf.Abs(o.r - c.r) + Mathf.Abs(o.g - c.g) + Mathf.Abs(o.b - c.b);
            if (d < bestD) { bestD = d; best = k; }
        }
        if (L.colors) Drawer.SelectColor(best);
    }

    // نرسم خط تلميح لما تقرب رويدا منه
    protected IEnumerator DrawHint(List<Vector3> path, Color c, float lead = 2.5f)
    {
        float x0 = Mathf.Min(path[0].x, path[path.Count - 1].x);
        while (x0 - R.x > lead) yield return null;
        PickColor(c);
        yield return DrawPath(path);
    }

    // الحل العام: نمسح الوحوش اللي قدامها ونرسم جسر فوق كل حفرة
    protected IEnumerator Generic()
    {
        foreach (Vector4 g in Gaps())
        {
            if (R.x > g.z) continue;
            float lead = L.Rain ? 1.3f : 2.4f;
            // الوحوش اللي قبل الحفرة
            while (g.x - R.x > lead)
            {
                foreach (ScribbleMonster m in FindObjectsByType<ScribbleMonster>(FindObjectsSortMode.None))
                {
                    float dx = m.transform.position.x - R.x;
                    if (dx > -0.5f && dx < 6f && m.transform.position.y > -3f) { yield return Scribble(m); break; }
                    // والوحوش اللي جنب الحفرة نمسحها بدري (قبل ما توصل رويدا)
                    float mx = m.transform.position.x;
                    if (g.x - R.x < 8f && mx > g.x - 5f && mx < g.z + 5f && m.transform.position.y > -3f) { yield return Scribble(m); break; }
                }
                yield return null;
            }
            yield return BridgeGap(g, lead);
        }
        // الوحوش اللي قبل الباب
        while (Gm.IsPlaying)
        {
            foreach (ScribbleMonster m in FindObjectsByType<ScribbleMonster>(FindObjectsSortMode.None))
            {
                float dx = m.transform.position.x - R.x;
                if (dx > -0.5f && dx < 6f && m.transform.position.y > -3f) { yield return Scribble(m); break; }
            }
            yield return null;
        }
    }
}
