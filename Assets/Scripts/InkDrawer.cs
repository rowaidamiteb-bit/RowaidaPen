using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// الرسم بالماوس أو بالإصبع: الرسمة تتحول لأنبوب حبر ثلاثي الأبعاد في نفس عمق رويدا (z = 0)
// - خط مفتوح  => منصة ثابتة تمشي عليها رويدا
// - شكل مغلق  => جسم صلب يطيح بالجاذبية ويتدحرج
public class InkDrawer : MonoBehaviour
{
    public float tubeRadius = 0.17f;
    public float pointSpacing = 0.12f;
    public float closeDistance = 0.7f;     // إذا آخر الخط قريب من أوله بهالمسافة يعتبر مغلق
    public float minClosedLength = 2.5f;
    public float minStrokeLength = 0.3f;
    public int colliderStep = 3;           // كل كم نقطة نحط جزء تصادم

    static PhysicsMaterial inkPhysics;

    readonly List<Vector3> points = new List<Vector3>();
    readonly Plane drawPlane = new Plane(Vector3.forward, Vector3.zero);
    float strokeLength;
    bool drawing;
    bool erasing;   // الرسمة الحالية شخبطة تمسح وحش
    GameObject stroke;
    Mesh strokeMesh;

    GameManager Game => GameManager.Instance;

    void Update()
    {
        // الماوس بالكمبيوتر، أو الإصبع بالجوال (الاثنين "مؤشر")
        Pointer pointer = Pointer.current;
        if (Game == null || pointer == null) return;
        if (AutoDrawing) return;   // الرسم الآلي (فيديو اللعب) شغال

        if (!Game.IsPlaying)
        {
            if (drawing) FinishStroke();
            return;
        }

        HandleColorKeys();
        Vector2 screen = pointer.position.ReadValue();
        bool pressed = pointer.press.wasPressedThisFrame, held = pointer.press.isPressed;

        // ضغطة على ألوان الحبر في الشاشة: نغير اللون وما نرسم
        if (pressed && ColorsAllowed && Game.UI.PaletteHit(screen, out InkColor picked))
        {
            SelectColor(picked);
            return;
        }
        // ضغطة على زر في الشاشة (إعادة، استراحة، قفز): ما نرسم
        if (pressed && OverButton(screen))
            return;
        if (pressed)
            BeginStroke(screen);
        else if (drawing && held)
            ContinueStroke(screen);

        if (drawing && !held)
            FinishStroke();
    }

    readonly List<UnityEngine.EventSystems.RaycastResult> uiHits = new List<UnityEngine.EventSystems.RaycastResult>();

    // فيه زر من أزرار الشاشة تحت الإصبع (أو الماوس)؟
    bool OverButton(Vector2 screen)
    {
        var es = UnityEngine.EventSystems.EventSystem.current;
        if (es == null) return false;
        uiHits.Clear();
        es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = screen }, uiHits);
        return uiHits.Count > 0;
    }

    // صوت القلم: يعلى ويسرع مع سرعة الرسم، ويسكت لما يوقف القلم
    float lastLength;
    float drawSpeed;

    void LateUpdate()
    {
        if (Game == null || Game.Sound == null || Game.IntroActive) return;
        float delta = drawing ? Mathf.Max(0f, strokeLength - lastLength) : 0f;
        lastLength = drawing ? strokeLength : 0f;
        float instant = delta / Mathf.Max(Time.deltaTime, 1e-4f);
        drawSpeed = Mathf.Lerp(drawSpeed, instant, 0.35f);
        Game.Sound.SetPencil(drawing && drawSpeed > 0.15f, drawSpeed);
    }

    // رسم تلقائي من نقاط جاهزة (للتجربة فقط)
    public void DebugDraw(List<Vector3> path)
    {
        if (Game == null || path.Count < 2) return;
        CancelStroke();
        BeginStrokeAt(path[0]);
        if (!drawing) return;
        for (int i = 1; i < path.Count && drawing; i++)
            ExtendTo(path[i]);
        if (drawing)
        {
            RebuildMesh();
            FinishStroke();
        }
    }

    // رسم آلي بالتدريج مثل الإصبع (لفيديو اللعب): يمشي على النقاط بسرعة speed متر بالثانية
    public bool AutoDrawing { get; private set; }

    public System.Collections.IEnumerator DrawAnimated(List<Vector3> path, float speed = 10f)
    {
        if (Game == null || path.Count < 2) yield break;
        CancelStroke();
        AutoDrawing = true;
        BeginStrokeAt(path[0]);
        if (!drawing) { AutoDrawing = false; yield break; }
        Vector3 pos = path[0];
        for (int i = 1; i < path.Count && drawing; i++)
        {
            while (drawing && Game.IsPlaying)
            {
                pos = Vector3.MoveTowards(pos, path[i], speed * Time.deltaTime);
                ExtendTo(pos);
                if ((pos - path[i]).sqrMagnitude < 1e-6f) break;
                yield return null;
            }
        }
        if (drawing)
        {
            RebuildMesh();
            FinishStroke();
        }
        AutoDrawing = false;
    }

    public void CancelStroke()
    {
        drawing = false;
        AutoDrawing = false;
        erasing = false;
        if (stroke != null) Destroy(stroke);
        stroke = null;
        points.Clear();
        strokeLength = 0f;
    }

    bool ScreenToWorld(Vector2 screen, out Vector3 world)
    {
        world = default;
        Camera cam = Camera.main;
        if (cam == null) return false;
        Ray ray = cam.ScreenPointToRay(screen);
        if (!drawPlane.Raycast(ray, out float distance)) return false;
        world = ray.GetPoint(distance);
        world.z = 0f;
        return true;
    }

    void BeginStroke(Vector2 screen)
    {
        if (ScreenToWorld(screen, out Vector3 p)) BeginStrokeAt(p);
    }

    void BeginStrokeAt(Vector3 p)
    {
        // لو بدأ الرسم فوق وحش: هذي شخبطة تمسحه (ما تصرف حبر وما تصير جسر)
        erasing = MonsterNear(p, 0.25f);
        if ((!erasing && Game.Ink <= 0.01f) || TouchesRowaida(p)) return;

        points.Clear();
        points.Add(p);
        strokeLength = 0f;
        drawing = true;

        stroke = new GameObject("Ink Stroke");
        stroke.transform.SetParent(Game.DrawingsRoot, false);
        strokeMesh = new Mesh { name = "Ink Tube" };
        stroke.AddComponent<MeshFilter>().sharedMesh = strokeMesh;
        stroke.AddComponent<MeshRenderer>().sharedMaterial = erasing ? Game.pencilMaterial : ColorsAllowed ? ColorMaterial(CurrentColor)
            : Game.CurrentLevel != null && Game.CurrentLevel.darkness ? NewFeatures.GlowInk() : PencilStyle.Material(Game);
    }

    float nextGraphite;

    void ContinueStroke(Vector2 screen)
    {
        if (ScreenToWorld(screen, out Vector3 target)) ExtendTo(target);
    }

    void ExtendTo(Vector3 target)
    {
        bool changed = false;
        while (true)
        {
            Vector3 last = points[points.Count - 1];
            float dist = Vector3.Distance(last, target);
            if (dist < pointSpacing) break;

            Vector3 dir = (target - last) / dist;
            Vector3 next = last + dir * pointSpacing;

            // ما نرسم فوق رويدا
            if (TouchesRowaida(next))
            {
                if (changed) RebuildMesh();
                FinishStroke();
                return;
            }

            if (erasing)
            {
                points.Add(next);
                if (points.Count > 120) points.RemoveAt(0);
                EraseMonstersAt(next, pointSpacing);
                changed = true;
                continue;
            }

            float used = Game.UseInk(pointSpacing);
            if (used < pointSpacing)
            {
                // خلص الحبر
                if (used > 0.01f)
                {
                    points.Add(last + dir * used);
                    strokeLength += used;
                }
                RebuildMesh();
                FinishStroke();
                return;
            }

            points.Add(next);
            strokeLength += pointSpacing;
            changed = true;
        }

        if (changed)
        {
            RebuildMesh();
            // فتات رصاص يطيح من رأس القلم وهو يرسم
            if (Time.time >= nextGraphite)
            {
                nextGraphite = Time.time + 0.045f;
                Fx.Graphite(points[points.Count - 1]);
            }
        }
    }

    bool TouchesRowaida(Vector3 p)
    {
        foreach (Collider c in Physics.OverlapSphere(p, tubeRadius + 0.05f))
            if (c.GetComponentInParent<RowaidaController>() != null) return true;
        return false;
    }

    void RebuildMesh()
    {
        TubeMesh.Build(strokeMesh, points, erasing ? 0.05f : tubeRadius, false, erasing ? 6 : 10);
    }

    // فيه وحش قريب من هالنقطة؟
    static bool MonsterNear(Vector3 p, float reach)
    {
        foreach (ScribbleMonster m in FindObjectsByType<ScribbleMonster>(FindObjectsSortMode.None))
            if (Vector3.Distance(m.EraseCenter, p) < m.EraseRadius + reach) return true;
        return false;
    }

    static void EraseMonstersAt(Vector3 p, float amount)
    {
        foreach (ScribbleMonster m in FindObjectsByType<ScribbleMonster>(FindObjectsSortMode.None))
            if (Vector3.Distance(m.EraseCenter, p) < m.EraseRadius) m.Erase(amount);
    }

    void FinishStroke()
    {
        drawing = false;

        // شخبطة المسح تختفي بعد شوي وما تصير جسر
        if (erasing)
        {
            if (stroke != null) Destroy(stroke, 0.3f);
            stroke = null;
            points.Clear();
            strokeLength = 0f;
            erasing = false;
            return;
        }

        if (strokeLength < minStrokeLength || points.Count < 2)
        {
            // خط قصير جدًا: نرجع الحبر ونحذفه
            Game.RefundInk(strokeLength);
            CancelStroke();
            return;
        }

        bool closed = strokeLength >= minClosedLength
                      && Vector3.Distance(points[0], points[points.Count - 1]) <= closeDistance;

        // نحفظ الرسمة عشان تطلع في دفتر رويدا بالنهاية
        DrawingMemory.Record(Game.LevelIndex, points);

        if (closed) MakeFallingShape();
        else MakePlatform();

        stroke = null;
        points.Clear();
        strokeLength = 0f;
    }

    void MakePlatform()
    {
        stroke.name = "Ink Platform";
        var lineMark = stroke.AddComponent<InkMark>();
        lineMark.closed = false;
        lineMark.path = points.ToArray();
        TubeMesh.Build(strokeMesh, points, tubeRadius, false);
        AddColliders(stroke.transform, points, false);
        AddRainErosion(points, false);
        ApplyColor(points, false);
        if (!ColorsAllowed) PencilStyle.Decorate(stroke);
        AddWindDrift();
        NewFeatures.OnLineMade(stroke, strokeLength, Game.CurrentLevel);
    }

    void MakeFallingShape()
    {
        stroke.name = "Ink Shape";
        var shapeMark = stroke.AddComponent<InkMark>();
        shapeMark.closed = true;

        // نخلي مركز الجسم في منتصف الشكل عشان يتدحرج صح
        Vector3 center = Vector3.zero;
        foreach (Vector3 p in points) center += p;
        center /= points.Count;

        var local = new List<Vector3>(points.Count);
        foreach (Vector3 p in points) local.Add(p - center);
        shapeMark.outline = local.ToArray();

        stroke.transform.position = center;
        TubeMesh.Build(strokeMesh, local, tubeRadius, true);
        AddColliders(stroke.transform, local, true);
        AddRainErosion(local, true);
        ApplyColor(local, true);
        if (!ColorsAllowed) PencilStyle.Decorate(stroke);

        var rb = stroke.AddComponent<Rigidbody>();
        rb.mass = Mathf.Max(0.5f, strokeLength * 0.4f);
        // لو انرسم الشكل داخل جدار، يطلع منه بهدوء بدل ما ينقذف
        rb.maxDepenetrationVelocity = 2f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.constraints = RigidbodyConstraints.FreezePositionZ
                         | RigidbodyConstraints.FreezeRotationX
                         | RigidbodyConstraints.FreezeRotationY;
        AddWindDrift();
        NewFeatures.OnShapeMade(stroke, Game.CurrentLevel);
    }

    // في مراحل المطر: الرسمة تنمسح بعد كم ثانية
    void AddRainErosion(List<Vector3> pts, bool closed)
    {
        LevelData level = Game.CurrentLevel;
        if (level == null || !level.Rain) return;
        stroke.AddComponent<InkErosion>().Init(strokeMesh, pts, tubeRadius, closed, level.rainEraseTime);
    }

    // في مراحل الريح: الريح تدفع الرسمة
    void AddWindDrift()
    {
        LevelData level = Game.CurrentLevel;
        if (level != null && level.Windy) stroke.AddComponent<InkDrift>();
    }

    // أجزاء تصادم على شكل كبسولات على طول الخط
    void AddColliders(Transform parent, List<Vector3> pts, bool closed)
    {
        BuildColliders(parent, pts, closed, tubeRadius, colliderStep, ColorPhysics());
    }

    public static void BuildColliders(Transform parent, IList<Vector3> pts, bool closed, float radius, int step = 3, PhysicsMaterial material = null)
    {
        if (inkPhysics == null)
            inkPhysics = new PhysicsMaterial("Ink") { dynamicFriction = 0.6f, staticFriction = 0.7f, bounciness = 0f };

        var simple = new List<Vector3>();
        for (int i = 0; i < pts.Count; i += step) simple.Add(pts[i]);
        if (!closed && simple[simple.Count - 1] != pts[pts.Count - 1]) simple.Add(pts[pts.Count - 1]);

        int count = closed ? simple.Count : simple.Count - 1;
        for (int i = 0; i < count; i++)
        {
            Vector3 a = simple[i];
            Vector3 b = simple[(i + 1) % simple.Count];
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.001f) continue;

            var go = new GameObject("Collider");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = (a + b) * 0.5f;
            go.transform.localRotation = Quaternion.LookRotation(d / len, Vector3.forward);

            var cap = go.AddComponent<CapsuleCollider>();
            cap.direction = 2;
            cap.radius = radius;
            cap.height = len + radius * 2f;
            cap.sharedMaterial = material != null ? material : inkPhysics;
        }
    }

    // ---------- ألوان الحبر (صفحة الألوان) ----------

    public InkColor CurrentColor { get; private set; } = InkColor.Black;
    static PhysicsMaterial bouncyPhysics, slipperyPhysics;

    public void SelectColor(InkColor c)
    {
        if (CurrentColor == c) return;
        CurrentColor = c;
        Game.Sound.PlayChomp();
    }

    bool ColorsAllowed => Game.CurrentLevel != null && Game.CurrentLevel.colors;

    Material ColorMaterial(InkColor c)
    {
        if (c == InkColor.Black) return Game.inkMaterial;
        return Game.Mat("Ink " + c, InkColorEffect.ColorOf(c), 0.5f, 0.1f);
    }

    PhysicsMaterial ColorPhysics()
    {
        if (!ColorsAllowed) return null;
        if (CurrentColor == InkColor.Red)
            return bouncyPhysics ??= new PhysicsMaterial("Bouncy Ink") { bounciness = 0.9f, bounceCombine = PhysicsMaterialCombine.Maximum, dynamicFriction = 0.4f, staticFriction = 0.4f };
        if (CurrentColor == InkColor.Blue)
            return slipperyPhysics ??= new PhysicsMaterial("Slippery Ink") { dynamicFriction = 0f, staticFriction = 0f, frictionCombine = PhysicsMaterialCombine.Minimum };
        return null;
    }

    // لما تخلص الرسمة: نعطيها قوة لونها
    void ApplyColor(List<Vector3> pts, bool closed)
    {
        if (!ColorsAllowed || CurrentColor == InkColor.Black) return;
        var fx = stroke.AddComponent<InkColorEffect>();
        fx.color = CurrentColor;
        if (CurrentColor == InkColor.Green && !closed) fx.StartGrowing(strokeMesh, pts, tubeRadius);
    }

    void HandleColorKeys()
    {
        var kb = Keyboard.current;
        if (kb == null || !ColorsAllowed) return;
        if (kb.digit1Key.wasPressedThisFrame) SelectColor(InkColor.Black);
        if (kb.digit2Key.wasPressedThisFrame) SelectColor(InkColor.Red);
        if (kb.digit3Key.wasPressedThisFrame) SelectColor(InkColor.Blue);
        if (kb.digit4Key.wasPressedThisFrame) SelectColor(InkColor.Green);
    }
}
