using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// حلول المراحل الخاصة (رقم المرحلة يبدأ من 1)
public partial class AutoSolver
{
    IEnumerator Solution(int index)
    {
        switch (index + 1)
        {
            case 8: return Hints();
            case 9: return Floaters();
            case 10: return UpsideDown();
            case 11: return SpilledInk();
            case 12: return Vanishing();
            case 13: return Snow();
            case 14: return Space();
            case 15: return Balloons();
            case 16: return Fire();
            case 17: return Portals();
            case 18: return Canyon();
            case 19: return Fireflies();
            case 20: return EraserChase();
            case 21: return Tide();
            case 22: return Hints(2.5f);
            case 23: return Octopus();
            case 24: return Whirlpools();
            case 25: return Lighthouse();
            case 26: return Rulers();
            case 27: return CrayonBox();
            case 28: return Calculator();
            case 29: return Scissors();
            case 30: return PencilCase();
            case 31: return Clocks();
            case 32: return Hourglasses();
            case 33: return Gears();
            case 34: return Alarms();
            case 35: return DayNightSolve();
            case 36: return Piano();
            case 37: return Drums();
            case 38: return Notes();
            case 39: return Strings();
            case 40: return Concert();
            case 41: return ForestSeeds();
            case 42: return ForestMushrooms();
            case 43: return ForestRiver();
            case 44: return ForestHive();
            case 45: return KitchenPot();
            case 46: return ChocolateRiver();
            case 47: return Oven();
            case 48: return CandyCastle();
            case 49: return LabPipes();
            case 50: return LabFreeze();
            case 51: return LabSize();
            case 52: return LabMad();
            case 53: return PixelWorld();
            case 54: return CodeWorld();
            case 55: return NumbersWorld();
            case 56: return BossWorld();
            case 57: return Clouds();
            case 58: return Stars();
            case 59: return Nightmare();
            case 60: return LastPageSolve();
            default: return null;   // الحل العام
        }
    }

    // نط عند x (لما تكون واقفة)
    IEnumerator JumpAt(float x)
    {
        while (R.x < x) yield return null;
        float end = Time.time + 1f;
        while (Time.time < end)
        {
            Gm.Rowaida.Jump();
            yield return null;
            if (Gm.Rowaida.GetComponent<Rigidbody>().linearVelocity.y > 1f) break;
        }
    }

    // ١٥ البالونات: سلال البالونات قبل ما توصل رويدا، والخط الأزرق، وآخر شي جسر نازل
    IEnumerator Balloons()
    {
        yield return Hints(6f);
        yield return BridgeGap(new Vector4(40f, 6.5f, 43f, 0f));
    }

    // ١٦ النار: الجسر أول ما تنطفي الحفرة، ودرع فوق راسها من نفخة التنين
    IEnumerator Fire()
    {
        var pits = new List<FirePit>(FindObjectsByType<FirePit>(FindObjectsSortMode.None));
        var fromF = typeof(FirePit).GetField("from", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var toF = typeof(FirePit).GetField("to", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var activeP = typeof(FirePit).GetProperty("Active", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        pits.Sort((a, b) => ((float)fromF.GetValue(a)).CompareTo((float)fromF.GetValue(b)));
        var shields = HintPaths(out var colors);
        int s = 0;
        foreach (FirePit pit in pits)
        {
            float from = (float)fromF.GetValue(pit), to = (float)toF.GetValue(pit);
            // الدروع اللي قبل الحفرة
            while (s < shields.Count && shields[s][0].x < from)
            {
                yield return DrawHint(shields[s], colors[s], 3.5f);
                s++;
            }
            while (from - R.x > 2.2f) yield return null;
            // أول ما تنطفي نرسم الجسر، ولو احترق قبل ما تعدي نرسمه مرة ثانية
            while (R.x < to + 0.3f && Gm.IsPlaying)
            {
                if (!(bool)activeP.GetValue(pit) && !RowaidaController.BridgeCovers(from, to, 0.15f))
                    yield return Draw(P(from - 0.35f, 0.15f), P(to + 0.45f, 0.15f));
                yield return null;
            }
        }
    }

    // شكل بيضاوي مغلق (كورة)
    IEnumerator Oval(float cx, float cy, float rx = 1.15f, float ry = 0.42f, float speed = 13f)
    {
        var pts = new List<Vector3>();
        for (int i = 0; i <= 20; i++)
        {
            float a = Mathf.PI * 2f * i / 20f;
            pts.Add(P(cx + Mathf.Cos(a) * rx, cy + Mathf.Sin(a) * ry));
        }
        pts.Add(pts[1]);
        yield return DrawPath(pts, speed);
    }

    // ١٧ البوابات: كورة فوق البوابة الزرقا تطيح على الزر، وجسر بعد البوابة الثالثة
    IEnumerator Portals()
    {
        // الكورة الأولى (البوابة ثابتة)
        while (R.x < 17.5f) yield return null;
        yield return Oval(23f, 4.7f);
        // لو ما انفتح الباب نعيدها
        yield return RetryBall(23f, 29.6f, false);
        // جسر البوابة الثالثة
        while (R.x < 31f) yield return null;
        yield return Draw(P(37.2f, 0.9f), P(41.4f, 0.1f));
        // الكورة الثانية: البوابة البرتقالية تمشي، نرميها لما تكون فوق الزر
        while (R.x < 40.5f) yield return null;
        yield return TimedBall();
        yield return RetryBall(44f, 48.1f, true);
    }

    IEnumerator TimedBall()
    {
        while (Mathf.Repeat(Time.time, 4f) < 0.7f || Mathf.Repeat(Time.time, 4f) > 0.8f) yield return null;
        yield return Oval(44f, 4.7f);
    }

    // إذا رويدا وقفت عند الباب المقفل فترة، نرسم الكورة مرة ثانية
    IEnumerator RetryBall(float cx, float gateX, bool timed)
    {
        float stuckSince = -1f;
        while (Gm.IsPlaying && R.x < gateX + 0.6f)
        {
            if (R.x > gateX - 1.2f) { if (stuckSince < 0f) stuckSince = Time.time; }
            else stuckSince = -1f;
            if (stuckSince > 0f && Time.time - stuckSince > 3f)
            {
                stuckSince = -1f;
                if (timed) yield return TimedBall(); else yield return Oval(cx, 4.7f);
            }
            yield return null;
        }
    }

    // ١٨ الوادي: جسور قصيرة بين أعمدة الحجر، ولو خطفها الطير نرسمها ورا
    IEnumerator Canyon()
    {
        foreach (Vector4 g in Gaps())
        {
            while (g.x - R.x > 2.2f) yield return null;
            while (R.x < g.z + 0.2f && Gm.IsPlaying)
            {
                if (!Gm.Rowaida.Held && !RowaidaController.BridgeCovers(g.x, g.z, (g.y + g.w) * 0.5f + 0.15f))
                    yield return Draw(P(Mathf.Max(g.x - 0.3f, R.x + 0.8f), g.y + 0.15f), P(g.z + 0.4f, g.w + 0.15f));
                yield return null;
            }
        }
    }

    // ١٩ اليراعات: جسور، وخطوط تلمس اليراعات اللي فوق
    IEnumerator Fireflies()
    {
        StartCoroutine(Generic());
        yield return Hints(3f);
    }

    // ٢٠ الممحاة الكبيرة: جسر، نمسح الوحش، أحمر ينطط فوق الجدار، جسر نازل، وخطوط فوق الأرض اللي تختفي
    IEnumerator EraserChase()
    {
        // الوحش ياكل الجسور: نمسحه أول
        while (R.x < -3f) yield return null;
        yield return EraseMonstersNear(-10f, 20f);
        StartCoroutine(EraseAhead());
        // الممحاة تمسح أي خط يبدأ وراها، فكل خط يبدأ بعد طرف الصفحة بشوي
        Drawer.SelectColor(InkColor.Black);
        while (R.x < 2f) yield return null;
        yield return Draw(P(4.2f, 0.15f), P(7.45f, 0.15f));
        // أحمر ينطط فوق الجدار
        while (R.x < 12.6f) yield return null;
        Drawer.SelectColor(InkColor.Red);
        yield return Draw(P(15.4f, 0.18f), P(16.7f, 0.18f));
        // جسر نازل من الجدار
        while (R.x < 20.6f) yield return null;
        Drawer.SelectColor(InkColor.Black);
        yield return Draw(P(23.2f, 2.65f), P(26.75f, 0.15f));
        var tiles = new List<Vector3>(L.vanishTiles);
        tiles.Sort((a, b) => a.x.CompareTo(b.x));
        foreach (Vector3 v in tiles)
        {
            while (v.x - R.x > v.z + 1.2f) yield return null;
            Drawer.SelectColor(InkColor.Black);
            yield return Draw(P(v.x + 0.1f, 0.14f), P(v.y + 0.7f, 0.14f));
        }
    }

    static float MinX(List<Vector3> p)
    {
        float m = float.MaxValue;
        foreach (Vector3 v in p) m = Mathf.Min(m, v.x);
        return m;
    }

    // ٢٣ الأخطبوط: كورة للذراع تاكلها وتنام، وبعدين الجسر
    IEnumerator Octopus()
    {
        var arms = new List<Tentacle>(FindObjectsByType<Tentacle>(FindObjectsSortMode.None));
        var fromF = typeof(Tentacle).GetField("from", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var toF = typeof(Tentacle).GetField("to", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var stateF = typeof(Tentacle).GetField("state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        arms.Sort((a, b) => ((float)fromF.GetValue(a)).CompareTo((float)fromF.GetValue(b)));
        foreach (Tentacle arm in arms)
        {
            float from = (float)fromF.GetValue(arm), to = (float)toF.GetValue(arm);
            while (from - R.x > 3.5f) yield return null;
            while (stateF.GetValue(arm).ToString() != "Sleeping" && Gm.IsPlaying)
            {
                if (stateF.GetValue(arm).ToString() == "Hungry")
                {
                    yield return Oval((from + to) * 0.5f, 1.4f, 0.75f, 0.6f);
                    yield return Wait(2.5f);
                }
                yield return null;
            }
            yield return Draw(P(from - 0.2f, 0.15f), P(to + 0.25f, 0.15f));
            while (R.x < to + 0.3f && Gm.IsPlaying) yield return null;
        }
    }

    // ٢٤ الدوامة: جسور مقوسة عالية فوق الدوامات
    IEnumerator Whirlpools()
    {
        yield return Arc(3.8f, 12.2f, 2.3f, 0.1f, 1.5f);
        yield return Arc(19.8f, 30.2f, 2.9f, 0.1f, 17.5f);
    }

    IEnumerator Arc(float x0, float x1, float h, float y, float triggerX)
    {
        while (R.x < triggerX) yield return null;
        var pts = new List<Vector3>();
        for (int i = 0; i <= 14; i++)
        {
            float t = i / 14f;
            pts.Add(P(Mathf.Lerp(x0, x1, t), y + 0.05f + h * Mathf.Sin(Mathf.PI * t)));
        }
        yield return DrawPath(pts, 14f);
    }

    // ٢٥ المنارة: قارب جنب كل صخرة
    IEnumerator Lighthouse()
    {
        float[] edges = { 4f, 13.9f, 24.9f, 35.9f };
        foreach (float edge in edges)
        {
            while (edge - R.x > 2.5f) yield return null;
            float tries = 0;
            while (R.x < edge + 2.5f && Gm.IsPlaying && tries < 4)
            {
                bool boatNear = false;
                foreach (SeaBoat b in FindObjectsByType<SeaBoat>(FindObjectsSortMode.None))
                    if (Mathf.Abs(b.transform.position.x - (edge + 1.4f)) < 3f) boatNear = true;
                if (!boatNear) { tries++; yield return Oval(edge + 1.45f, 0.4f); yield return Wait(1.5f); }
                yield return null;
            }
            while (R.x < edge + 4f && Gm.IsPlaying) yield return null;
        }
    }

    // أي سرطان (أو عقرب) قريب قدامها: خط يلمسه يقلبه على ظهره
    IEnumerator CrabFlipper()
    {
        var stateF = typeof(Crab).GetField("state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        while (Gm.IsPlaying)
        {
            foreach (Crab c in FindObjectsByType<Crab>(FindObjectsSortMode.None))
            {
                if (stateF.GetValue(c).ToString() == "Flipped") continue;
                Vector3 p = c.transform.position;
                float dx = p.x - R.x;
                if (dx > 0.8f && dx < 3.6f && !Gm.Rowaida.Held && Mathf.Abs(p.y - R.y) < 2.5f)
                {
                    // خط مايل لفوق (مثل منحدر صغير) عشان ما يسد طريق رويدا
                    float s = p.y - 0.28f;
                    yield return Drawer.DrawAnimated(new List<Vector3> { P(Mathf.Max(p.x - 1.3f, R.x + 0.6f), s + 0.15f), P(p.x + 0.5f, s + 0.7f) }, 14f);
                    yield return Wait(0.4f);
                    break;
                }
            }
            yield return null;
        }
    }

    // ٢١ المد والجزر
    IEnumerator Tide()
    {
        yield return Hints(3f);
        // تل فوق كل سلطعون: رويدا تطلع عليه وتعدي من فوقه (فكرة رويدا)
        yield return Hill(31.2f, 0.95f, 37.9f, 0.95f, 2.5f, 27.5f);
        yield return Hill(38.3f, 0.95f, 43.4f, 0.95f, 2.6f, 34f);
    }

    // خط على شكل تل من (x0,y0) لـ (x1,y1) وأعلى نقطة فيه بارتفاع h
    IEnumerator Hill(float x0, float y0, float x1, float y1, float h, float triggerX)
    {
        while (R.x < triggerX) yield return null;
        var pts = new List<Vector3>();
        for (int i = 0; i <= 12; i++)
        {
            float t = i / 12f;
            pts.Add(P(Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t) + (h - Mathf.Lerp(y0, y1, 0.5f)) * Mathf.Sin(Mathf.PI * t)));
        }
        yield return DrawPath(pts, 14f);
    }

    static object Get(object o, string field) =>
        o.GetType().GetField(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public)?.GetValue(o)
        ?? o.GetType().GetProperty(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public)?.GetValue(o);

    // الأقلام والجذوع اللي تتدحرج: ننط فوقها
    IEnumerator HazardJumper()
    {
        while (Gm.IsPlaying)
        {
            foreach (TimedHazard h in FindObjectsByType<TimedHazard>(FindObjectsSortMode.None))
            {
                var spec = (HazardSpec)Get(h, "spec");
                if (spec.kind != "pencil" && spec.kind != "rollinglog") continue;
                if (!(bool)Get(h, "On")) continue;
                float gap = ((Transform)Get(h, "model")).position.x - R.x;
                if (gap > 0.5f && gap < 1.6f && Mathf.Abs(R.y - spec.y) < 1.6f) Gm.Rowaida.Jump(true);
            }
            yield return null;
        }
    }

    // ٢٦ المسطرة: كورة كبيرة على طرف المسطرة اليمين
    IEnumerator Rulers()
    {
        var rulers = new List<Vector4>(L.rulers);
        foreach (Vector4 r in rulers)
        {
            while (r.x - R.x > 4.5f) yield return null;
            RulerSeesaw saw = null;
            foreach (RulerSeesaw s in FindObjectsByType<RulerSeesaw>(FindObjectsSortMode.None))
                if (Mathf.Abs((float)Get(s, "pivotX") - r.z) < 0.1f) saw = s;
            float cx = r.y - 1.6f;
            float y = (cx - r.z) * Mathf.Tan(28f * Mathf.Deg2Rad) + 1.9f;
            int tries = 0;
            while ((float)Get(saw, "angle") > 2f && tries++ < 3 && Gm.IsPlaying)
            {
                yield return Oval(cx, y);
                yield return WaitUntil(() => (float)Get(saw, "angle") < 2f, 3f);
            }
            while (R.x < r.y + 0.3f && Gm.IsPlaying) yield return null;
        }
    }

    // ٢٧ صندوق الألوان: خط بلون كل باب، وجسور بين الصفحات
    IEnumerator CrayonBox()
    {
        var gaps = Gaps();
        var gates = new List<Vector3>(L.colorGates);
        int gi = 0;
        foreach (Vector3 gate in gates)
        {
            while (gi < gaps.Count && gaps[gi].x < gate.x)
            {
                yield return BridgeGap(gaps[gi]);
                gi++;
            }
            while (gate.x - R.x > 3f) yield return null;
            if (gate.z > 0f)
            {
                // الباب البنفسجي: نص أحمر ونص أزرق على نفس الباب
                yield return GateLine(gate.x - 0.45f, (int)gate.y, 0.7f, 1.6f);
                yield return GateLine(gate.x - 0.45f, (int)gate.z, 1.8f, 2.7f);
            }
            else yield return GateLine(gate.x - 0.45f, (int)gate.y);
        }
        for (; gi < gaps.Count; gi++) yield return BridgeGap(gaps[gi]);
    }

    IEnumerator GateLine(float x, int color, float y0 = 0.8f, float y1 = 2.6f)
    {
        Drawer.SelectColor(color == 1 ? InkColor.Red : color == 2 ? InkColor.Blue : InkColor.Green);
        yield return Draw(P(x, y0), P(x, y1));
        Drawer.SelectColor(InkColor.Black);
    }

    // ٢٨ الآلة الحاسبة: كور على الأزرار اللي مجموعها رقم الشاشة
    IEnumerator Calculator()
    {
        StartCoroutine(Generic());
        var puzzles = new List<CalcPuzzle>(FindObjectsByType<CalcPuzzle>(FindObjectsSortMode.None));
        puzzles.Sort((a, b) => ((CalcSpec)Get(a, "spec")).gateX.CompareTo(((CalcSpec)Get(b, "spec")).gateX));
        foreach (CalcPuzzle c in puzzles)
        {
            var spec = (CalcSpec)Get(c, "spec");
            var caps = (List<Transform>)Get(c, "keyCaps");
            while (spec.gateX - R.x > 5f) yield return null;
            // نختار زرين مجموعهم الرقم
            int a = -1, b = -1;
            for (int i = 0; i < spec.keys.Length && a < 0; i++)
                for (int j = i + 1; j < spec.keys.Length; j++)
                    if (spec.keys[i] + spec.keys[j] == spec.target) { a = i; b = j; break; }
            foreach (int k in new[] { a, b })
            {
                // نتوقع مكان الزر لما يخلص الرسم (لو اللوحة تتحرك)
                float lead = 0.25f;
                float kx = caps[k].position.x;
                if (spec.move > 0f) kx += (Mathf.Sin((Time.time + lead) * 0.7f) - Mathf.Sin(Time.time * 0.7f)) * spec.move;
                yield return Circle(P(kx, caps[k].position.y + 0.62f), 0.45f, 16);
                yield return Wait(0.5f);
            }
            while (R.x < spec.gateX + 0.5f && Gm.IsPlaying) yield return null;
        }
    }

    // ٢٩ المقص: كورة بين الشفرات، وبعدين الجسر
    IEnumerator Scissors()
    {
        var all = new List<GiantScissors>(FindObjectsByType<GiantScissors>(FindObjectsSortMode.None));
        all.Sort((a, b) => ((float)Get(a, "from")).CompareTo((float)Get(b, "from")));
        foreach (GiantScissors s in all)
        {
            float from = (float)Get(s, "from"), to = (float)Get(s, "to");
            while (from - R.x > 3.5f) yield return null;
            int tries = 0;
            while ((float)Get(s, "jamAngle") < 0f && tries++ < 3 && Gm.IsPlaying)
            {
                yield return Oval((from + to) * 0.5f, 1.6f);
                yield return WaitUntil(() => (float)Get(s, "jamAngle") >= 0f, 2.5f);
            }
            yield return Draw(P(from - 0.2f, 0.15f), P(to + 0.25f, 0.15f));
            while (R.x < to + 0.3f && Gm.IsPlaying) yield return null;
        }
    }

    // ٣٠ المقلمة: نسكر السحاب، خط فوق الصمغ، البراية ناكلها خط وبعدين الجسر
    IEnumerator PencilCase()
    {
        yield return DrawHint(new List<Vector3> { P(5.3f, 0.3f), P(10.8f, 0.3f) }, Color.black, 2.5f);
        yield return GlueLine(14f, 17f);
        // البراية
        Sharpener sh = FindAnyObjectByType<Sharpener>();
        while (20f - R.x > 3.5f) yield return null;
        while (!(bool)Get(sh, "IsBusy") && Gm.IsPlaying)
        {
            if (Get(sh, "eating") == null) yield return Draw(P(20.5f, 0.6f), P(22.5f, 0.6f));
            yield return WaitUntil(() => (bool)Get(sh, "IsBusy"), 3f);
        }
        yield return Draw(P(19.8f, 0.15f), P(25.25f, 0.15f));
        yield return GlueLine(29.5f, 32.5f);
        yield return DrawHint(new List<Vector3> { P(40.3f, 0.3f), P(46.3f, 0.3f) }, Color.black, 2.5f);
    }

    IEnumerator GlueLine(float from, float to)
    {
        while (from - R.x > 2f) yield return null;
        yield return Draw(P(from - 0.4f, 0.17f), P(to + 0.4f, 0.17f));
    }

    // ٣١ الساعة: خط صغير تحت مكان العقرب لما يستوي
    IEnumerator Clocks()
    {
        foreach (Vector3 c in L.clocks)
        {
            while (c.x - R.x > 4f) yield return null;
            yield return Draw(P(c.y - 2.4f, -0.5f), P(c.y - 0.6f, -0.5f));
            while (R.x < c.y + 0.3f && Gm.IsPlaying) yield return null;
        }
    }

    // ٣٢ الساعة الرملية: خط يلمس كل ساعة رملية، ونقلب العقارب
    IEnumerator Hourglasses()
    {
        StartCoroutine(ScorpionHills());
        foreach (Vector4 h in L.hourglasses)
        {
            while (h.x - R.x > 3.5f) yield return null;
            yield return Draw(P(h.z - 1.1f, h.w - 1.0f), P(h.z - 0.6f, h.w - 0.4f));
        }
    }

    // تل صغير فوق كل عقرب (مثل السلطعون): رويدا تطلع عليه وتعدي من فوقه
    IEnumerator ScorpionHills()
    {
        foreach (Vector3 s in L.scorpions)
        {
            while (s.x - R.x > 3.2f) yield return null;
            yield return Hill(s.x - 0.6f, s.z + 0.15f, s.y + 0.5f, s.z + 0.15f, s.z + 2.1f, -99f);
        }
    }

    // ٣٣ التروس: خط يوصل كل ترسين ورا بعض
    IEnumerator Gears()
    {
        foreach (GearSpec g in L.gearBridges)
        {
            while (g.from - R.x > 4f) yield return null;
            for (int i = 0; i < g.gears.Length - 1; i++)
            {
                Vector3 a = g.gears[i], b = g.gears[i + 1];
                Vector3 ca = P(a.x, a.y), cb = P(b.x, b.y);
                Vector3 dir = (cb - ca).normalized;
                yield return Draw(ca + dir * (a.z * 0.85f), cb - dir * (b.z * 0.85f));
            }
            while (R.x < g.to + 0.3f && Gm.IsPlaying) yield return null;
        }
    }

    // ٣٤ المنبه: كورة على زر كل منبه، وآخر واحد طريق مايل تتدحرج عليه الكورة
    IEnumerator Alarms()
    {
        StartCoroutine(Generic());
        foreach (Vector4 a in L.alarms)
        {
            while (a.x - R.x > 4.5f) yield return null;
            var sleeper = FindSleeper(a.x);
            int tries = 0;
            while (Gm.IsPlaying && tries++ < 3 && sleeper != null && (float)Get(sleeper, "ringT") < 0f)
            {
                if (a.w > 0.5f)
                {
                    // سقف فوقه: طريق مايل من اليمين، والكورة فوقه
                    if (tries == 1)
                    {
                        yield return Draw(P(43f, 4.4f), P(39.1f, 3.2f));
                        yield return Circle(P(43.2f, 5.25f), 0.5f, 16);
                    }
                    else yield return Circle(P(39.75f, 3.95f), 0.45f, 16);   // ما وصلت: كورة صغيرة جنب المنبه تحت السقف
                }
                else yield return Oval(a.y, a.z + 2f, 0.7f, 0.5f);
                yield return WaitUntil(() => (float)Get(sleeper, "ringT") >= 0f, 3f);
            }
            while (R.x < a.x + 1f && Gm.IsPlaying) yield return null;
        }
    }

    AlarmSleeper FindSleeper(float x)
    {
        foreach (AlarmSleeper s in FindObjectsByType<AlarmSleeper>(FindObjectsSortMode.None))
            if (Mathf.Abs((float)Get(s, "sleeperX") - x) < 0.5f) return s;
        return null;
    }

    // ٣٥ الليل والنهار: لما توقف رويدا تستنى الوقت الثاني، نلمس قرص الشمس والقمر بخط
    IEnumerator DayNightSolve()
    {
        DayNight dn = FindAnyObjectByType<DayNight>();
        while (Gm.IsPlaying)
        {
            if ((bool)Get(dn, "holding"))
            {
                Transform dial = (Transform)Get(dn, "dial");
                Vector3 d = dial.position;
                yield return Draw(P(d.x - 0.5f, d.y - 0.5f), P(d.x + 0.5f, d.y + 0.5f));
                yield return Wait(0.8f);
            }
            yield return null;
        }
    }

    // ٣٦ البيانو: كور على المفاتيح بترتيب ألوان النوتة
    IEnumerator Piano()
    {
        StartCoroutine(Generic());
        var all = new List<PianoPuzzle>(FindObjectsByType<PianoPuzzle>(FindObjectsSortMode.None));
        all.Sort((a, b) => ((PianoSpec)Get(a, "spec")).gateX.CompareTo(((PianoSpec)Get(b, "spec")).gateX));
        foreach (PianoPuzzle p in all)
        {
            var spec = (PianoSpec)Get(p, "spec");
            var keys = (List<Transform>)Get(p, "keys");
            while (spec.gateX - R.x > 5f) yield return null;
            int tries = 0;
            while ((float)Get(p, "openT") < 0f && tries++ < 2 && Gm.IsPlaying)
            {
                foreach (int k in spec.song)
                {
                    yield return Circle(P(keys[k].position.x, keys[k].position.y + 0.7f), 0.45f, 16);
                    yield return Wait(0.45f);
                }
                yield return WaitUntil(() => (float)Get(p, "openT") >= 0f, 2f);
            }
            while (R.x < spec.gateX + 0.5f && Gm.IsPlaying) yield return null;
        }
    }

    // ٣٧ الطبول: دايرة بقاع كل حفرة تصير طبل
    IEnumerator Drums()
    {
        foreach (Vector3 d in L.drumPits)
        {
            while (R.x < d.x + 0.3f) yield return null;
            yield return Oval((d.x + d.y) * 0.5f + 0.4f, d.z + 1.3f);
            while (R.x < d.y + 0.5f && Gm.IsPlaying) yield return null;
        }
    }

    // ٣٨ النوتات: طريق مثل التلال يمر بالنوتات (ويبعد عن النوتات الزعلانة)
    IEnumerator Notes()
    {
        yield return Path(0.4f, P(4f, 0.15f), P(8f, 2.3f), P(12f, 0.15f));
        yield return Path(16.3f, P(18.8f, 0.15f), P(22.5f, 2.3f), P(25.5f, 3.4f), P(28.5f, 2.6f), P(32.3f, 0.15f));
        yield return Path(35.3f, P(37.6f, 0.15f), P(42.5f, 3.1f), P(45.2f, 3.3f), P(48f, 2.1f), P(51.4f, 0.15f));
    }

    // خط ناعم يمر بالنقاط (منحنى) لما توصل رويدا لـ triggerX
    IEnumerator Path(float triggerX, params Vector3[] knots)
    {
        while (R.x < triggerX) yield return null;
        var pts = new List<Vector3>();
        for (int i = 0; i < knots.Length - 1; i++)
            for (int k = 0; k < 8; k++)
            {
                float t = k / 8f, s = (1f - Mathf.Cos(Mathf.PI * t)) * 0.5f;
                pts.Add(P(Mathf.Lerp(knots[i].x, knots[i + 1].x, t), Mathf.Lerp(knots[i].y, knots[i + 1].y, s)));
            }
        pts.Add(knots[knots.Length - 1]);
        yield return DrawPath(pts, 14f);
    }

    // ٣٩ الأوتار: خط صغير يلمس الوتر يسكته (ونعيده لو رجع يهتز قبل ما تعدي)
    IEnumerator Strings()
    {
        var all = new List<StringBridge>(FindObjectsByType<StringBridge>(FindObjectsSortMode.None));
        // كل الأوتار القريبة مع بعض (رويدا ممكن تستنى على وتر قبل الوتر اللي بعده)
        while (Gm.IsPlaying)
        {
            foreach (StringBridge s in all)
            {
                float from = (float)Get(s, "from"), to = (float)Get(s, "to");
                if (from - R.x < 2.2f && R.x < to + 0.2f && !(bool)Get(s, "Muted"))
                {
                    yield return Draw(P((from + to) * 0.5f, 1.4f), P((from + to) * 0.5f, 0.4f));
                    break;
                }
            }
            yield return null;
        }
    }

    // ٤٠ اللحن الأخير: نوتات (دواير صغيرة) بأماكنها المنقطة على كل سطر
    IEnumerator Concert()
    {
        foreach (StaffSpec st in L.staffs)
        {
            while (st.from - R.x > 4f) yield return null;
            foreach (Vector2 n in st.notes)
                yield return Circle(P(n.x, st.top + n.y * 0.24f), 0.42f, 16);
            while (R.x < st.to + 0.3f && Gm.IsPlaying) yield return null;
        }
    }

    // نط عند x لو فيه جذع مقطوع
    IEnumerator StumpJumps()
    {
        var stumps = new List<Vector2>(L.stumps);
        stumps.Sort((a, b) => a.x.CompareTo(b.x));
        foreach (Vector2 s in stumps) yield return JumpAt(s.x - 1.3f);
    }

    // شبكة عنكبوت: خط يقطعها
    IEnumerator CutWeb(float x, float top)
    {
        while (x - R.x > 3.2f) yield return null;
        yield return Draw(P(x - 0.3f, top + 2.6f), P(x + 0.3f, top + 0.9f));
    }

    // بذرة (دايرة) تطيح بحفرة التراب
    IEnumerator Seed(Vector3 pit)
    {
        while (pit.x - R.x > 3.5f) yield return null;
        yield return Oval((pit.x + pit.y) * 0.5f, pit.z + 2.4f);
    }

    // فطرة نايمة: خط يلمسها تصحى
    IEnumerator WakeMushroom(Vector3 m)
    {
        while (m.x - R.x > 4f) yield return null;
        yield return Draw(P(m.x - 0.5f, m.y + 1.4f), P(m.x + 0.5f, m.y + 0.6f));
    }

    // نهر بجذوع: خط على النهر يصير حبل
    IEnumerator RiverRope(Vector3 r)
    {
        while (r.x - R.x > 3.5f) yield return null;
        yield return Draw(P(r.x + 1f, -0.6f), P(r.y - 1f, -0.6f));
    }

    // خلية نحل: دايرة تصير وردة تلهي النحل
    IEnumerator Flower(Vector3 h)
    {
        while (h.x - h.z - R.x > 3f) yield return null;
        yield return Circle(P(h.x - h.z - 1.2f, h.y + 2.2f), 0.5f, 16);
    }

    // ٤١ مدخل الغابة
    IEnumerator ForestSeeds()
    {
        StartCoroutine(StumpJumps());
        yield return CutWeb(2.5f, 0f);
        yield return Seed(L.seedPits[0]);
        // الشجرة اليابسة: خط يلمسها من فوق تطيح جسر
        Vector3 d = L.deadTrees[0];
        while (d.x - R.x > 4f) yield return null;
        float len = d.y - d.x + 1.6f;
        yield return Draw(P(d.x - 1.1f, d.z + len * 0.75f), P(d.x + 0.1f, d.z + len * 0.6f));
    }

    // ٤٢ بستان الفطر
    IEnumerator ForestMushrooms()
    {
        // القنفذ: خط قدامه
        Hedgehog hog = FindAnyObjectByType<Hedgehog>();
        while (hog != null && (bool)(Get(hog, "stopT") is float st && st < 0f))
        {
            Vector3 p = hog.transform.position;
            float dx = p.x - R.x;
            if (dx > 1.3f && dx < 5f) { yield return Draw(P(p.x - 0.3f, p.y + 0.7f), P(p.x + 0.3f, p.y - 0.3f)); yield return Wait(0.5f); }
            yield return null;
            if (R.x > 10.5f) break;
        }
        // الكرمة: خط تحت طرفها يطولها
        VineSwing vine = FindAnyObjectByType<VineSwing>();
        while (12.8f - R.x > 3f) yield return null;
        Vector3 pv = (Vector3)Get(vine, "pivot");
        yield return Draw(P(pv.x - 2.6f, pv.y - 4.0f), P(pv.x + 2.6f, pv.y - 4.0f));
        // البومة: دايرة على عيونها
        OwlWatch owl = FindAnyObjectByType<OwlWatch>();
        while (25f - 3f - R.x > 4f) yield return null;
        Vector3 head = ((Transform)Get(owl, "head")).position;
        yield return Circle(head, 0.45f, 16);
        yield return WakeMushroom(L.mushrooms[0]);
    }

    // ٤٣ ضفاف النهر
    IEnumerator ForestRiver()
    {
        yield return RiverRope(L.rivers[0]);
        Vector3 pond = L.turtlePonds[0];
        while (pond.x - R.x > 3.5f) yield return null;
        yield return Circle(P((pond.x + pond.y) * 0.5f, pond.z - 0.3f), 0.5f, 16);
        yield return CutWeb(L.webs[0].x, L.webs[0].y);
    }

    // ٤٤ خلية النحل
    IEnumerator ForestHive()
    {
        yield return Flower(L.hives[0]);
        yield return Seed(L.seedPits[0]);
        yield return GlueLine(L.honeys[0].x, L.honeys[0].y);
        yield return Flower(L.hives[1]);
        yield return WakeMushroom(L.mushrooms[0]);
        yield return RiverRope(L.rivers[0]);
        yield return Flower(L.hives[2]);
    }

    // خط صغير يلمس شي (زر، مقبض، مكون...)
    IEnumerator Touch(Vector3 p, float size = 0.45f)
    {
        yield return Draw(P(p.x - size, p.y + size * 0.7f), P(p.x + size, p.y - size * 0.7f));
    }

    IEnumerator CandyGateLift(Vector2 g)
    {
        while (g.x - R.x > 3.2f) yield return null;
        yield return Draw(P(g.x - 1.6f, g.y + 1.2f), P(g.x + 0.4f, g.y + 1.2f));
    }

    // نهر الشوكولاتة: دواير تصير مارشملو بكل مكان
    IEnumerator Marshmallows(Vector3 r)
    {
        while (r.x - R.x > 3.5f) yield return null;
        int n = Mathf.Max(2, Mathf.RoundToInt((r.y - r.x) / 1.5f));
        float w = (r.y - r.x) / n;
        for (int i = 0; i < n; i++)
            yield return Circle(P(r.x + (i + 0.5f) * w, r.z + 0.6f), 0.45f, 16);
    }

    IEnumerator Pancake(Vector3 s)
    {
        while (s.x - R.x > 3.5f) yield return null;
        PancakeFlip pf = null;
        foreach (PancakeFlip p in FindObjectsByType<PancakeFlip>(FindObjectsSortMode.None))
            if (Mathf.Abs((float)Get(p, "from") - s.x) < 0.1f) pf = p;
        if (pf == null || (float)Get(pf, "flipT") >= 0f) yield break;   // انقلبت من قبل
        // خط مرتفع فوق المقلاة (أعلى من رويدا، فكرة رويدا): يلمسها وينمسح
        yield return Draw(P(s.x - 1.5f, s.z + 1.35f), P(s.x - 0.15f, s.z + 1.35f));
    }

    // ٤٥ قدر الطبخ: المكونات بترتيب الوصفة، ومغناطيس للثلاجة
    IEnumerator KitchenPot()
    {
        RecipePot pot = FindAnyObjectByType<RecipePot>();
        var items = (Transform[])Get(pot, "items");
        while (6f - R.x > 3.5f) yield return null;
        foreach (int i in new[] { 1, 0, 2 })
        {
            yield return Touch(items[i].position);
            yield return Wait(1.2f);
        }
        Vector3 f = L.fridges[0];
        while (f.x - f.z - R.x > 3f) yield return null;
        yield return Circle(P(f.x + 1.4f, f.y + 1.6f), 0.5f, 16);
    }

    // ٤٦ نهر الشوكولاتة
    IEnumerator ChocolateRiver()
    {
        yield return CandyGateLift(L.candyGates[0]);
        yield return Marshmallows(L.chocoRivers[0]);
        GumballPit gp = FindAnyObjectByType<GumballPit>();
        while (L.gumballPits[0].x - R.x > 3.5f) yield return null;
        yield return Touch(((Transform)Get(gp, "crank")).position);
    }

    // ٤٧ الفرن والمقلاة
    IEnumerator Oven()
    {
        yield return Pancake(L.pancakePans[0]);
        Conveyor cv = FindAnyObjectByType<Conveyor>();
        while (L.conveyors[0].x - R.x > 3f) yield return null;
        yield return Touch(((Transform)Get(cv, "lever")).position + Vector3.up * 0.4f);
        OvenDoor od = FindAnyObjectByType<OvenDoor>();
        while (L.ovenDoors[0].x - R.x > 4f) yield return null;
        yield return Touch(((Transform)Get(od, "knob")).position);
    }

    // ٤٨ قلعة الحلوى
    IEnumerator CandyCastle()
    {
        // الدببة: حلاوة تلهيها، وبعدين الجسر بسرعة
        Vector4 jb = L.jellyBears[0];
        JellyBears bears = FindAnyObjectByType<JellyBears>();
        while (jb.x - R.x > 3.5f) yield return null;
        int tries = 0;
        while (R.x < jb.y + 0.2f && Gm.IsPlaying)
        {
            if (!(bool)Get(bears, "Busy") && tries < 4) { tries++; yield return Circle(P(jb.x - 1.6f, jb.z + 2.6f), 0.5f, 16); yield return Wait(0.6f); }
            if ((bool)Get(bears, "Busy") && !RowaidaController.BridgeCovers(jb.x, jb.y, jb.z + 0.15f))
                yield return Draw(P(jb.x - 0.3f, jb.z + 0.15f), P(jb.y + 0.4f, jb.z + 0.15f));
            yield return null;
        }
        // الكيكة: درج كريمة، ونطفي الشموع
        Vector3 cake = L.cakes[0];
        CakeTower ct = FindAnyObjectByType<CakeTower>();
        while (cake.x - R.x > 4.5f) yield return null;
        yield return Draw(P(cake.x - 3.4f, 0.15f), P(cake.x + 0.25f, cake.z + 0.15f));
        var flames = (List<Transform>)Get(ct, "flames");
        foreach (Transform fl in flames) yield return Touch(fl.position, 0.35f);
        yield return Marshmallows(L.chocoRivers[0]);
        yield return CandyGateLift(L.candyGates[0]);
        yield return Pancake(L.pancakePans[0]);
    }

    // ٤٩ أنابيب الألوان
    IEnumerator LabPipes()
    {
        // أنبوب من كل خزان (أحمر وأزرق) للدورق = بنفسجي
        while (R.x < 4f) yield return null;
        Vector4 fl = L.labFlasks[0];
        Vector3 mouth = P(fl.x, fl.y + 2.3f);
        foreach (Vector4 tap in L.labTaps)
        {
            Vector3 nozzle = P(tap.x, tap.y - 1.1f);
            yield return Draw(nozzle + P(0f, -0.1f), mouth + P(Mathf.Sign(tap.x - fl.x) * 0.25f, 0.15f));
            yield return Wait(0.3f);
        }
        // السلايم: ثلاث دواير ياكلها
        Vector4 sl = L.slimeFriends[0];
        while (sl.w - R.x > 4f) yield return null;
        SlimeFriend slime = FindAnyObjectByType<SlimeFriend>();
        int tries = 0;
        while ((float)Get(slime, "jumpT") < 0f && tries++ < 6 && Gm.IsPlaying)
        {
            yield return Circle(P(sl.w - 1.2f, sl.z + 3.2f), 0.5f, 16);
            yield return Wait(1.2f);
        }
        // سلك من البطارية لمحرك المصعد
        Vector4 c = L.circuitLifts[0];
        while (c.x - R.x > 3f) yield return null;
        yield return Draw(P(c.x + 1.7f, c.y + 2.6f), P(c.z - 0.95f, c.y + c.w + 2.2f));
    }

    // ٥٠ التجميد والذوبان
    IEnumerator LabFreeze()
    {
        Vector4 fp = L.freezePools[0];
        Vector3 nozzle = P(fp.w + 1.1f, fp.z + 1.9f);
        while (R.x < nozzle.x - 4.5f) yield return null;
        yield return Draw(nozzle, P((fp.x + fp.y) * 0.5f, fp.z + 0.4f));
        Vector4 iw = L.iceWalls[0];
        while (iw.w - R.x > 3.5f) yield return null;
        yield return Draw(P(iw.w, iw.y + 1.55f), P(iw.x - 0.5f, iw.y + 1.7f));
        // مظلة طويلة تحت سقف الثلج
        Vector3 ic = L.icicles[0];
        while (ic.x - R.x > 4f) yield return null;
        yield return Draw(P(ic.x - 0.8f, 2.4f), P(ic.y + 0.8f, 2.4f));
    }

    // ٥١ التكبير والتصغير
    IEnumerator LabSize()
    {
        Vector4 ray = L.sizeRays[0];
        while (R.x < -4.5f) yield return null;
        yield return Circle(P(ray.x, ray.z + 3.3f), 0.5f, 16);
        // خط صغير داخل شعاع التكبير
        Vector4 g = L.growBeams[0];
        while (g.x - R.x > 4.5f) yield return null;
        yield return Draw(P(g.x - 0.6f, g.y + 0.15f), P(g.x + 0.6f, g.y + 0.15f));
        // دايرة بالسطل ترفع المنصة
        Vector4 pl = L.pulleyLifts[0];
        while (pl.x - R.x > 3f) yield return null;
        yield return Circle(P(pl.w, pl.y + 2.7f + pl.z + 0.6f), 0.5f, 16);
    }

    // ٥٢ البركان: درج لكل درجة (والروبوت ينسخ بعضها)
    IEnumerator LabMad()
    {
        float prevTop = 0f;
        var walls = new List<Block>(L.blocks);
        walls.Sort((a, b) => a.center.x.CompareTo(b.center.x));
        foreach (Block w in walls)
        {
            float left = w.center.x - w.size.x * 0.5f, top = w.center.y + w.size.y * 0.5f;
            if (top <= prevTop + 0.5f) { prevTop = Mathf.Max(prevTop, top); continue; }
            while (left - R.x > 3.2f) yield return null;
            yield return Wait(0.2f);
            if (!RowaidaController.BridgeCovers(left - 2f, left, (prevTop + top) * 0.5f))
                yield return Draw(P(Mathf.Max(left - 2.7f, R.x + 0.7f), prevTop + 0.15f), P(left + 0.25f, top + 0.15f));
            while (R.x < left + 0.3f && Gm.IsPlaying) yield return null;
            prevTop = top;
        }
    }

    // ٥٣ عالم البكسل
    IEnumerator PixelWorld()
    {
        // خط يمر على العملات (قوس فوق الطريق)
        Vector4 cg = L.coinGates[0];
        while (R.x < -4f) yield return null;
        yield return Path(-99f, P(cg.x - 0.3f, cg.z + 2.7f), P((cg.x + cg.y) * 0.5f, cg.z + 4.1f), P(cg.y + 0.3f, cg.z + 2.7f));
        // صندوق يطيح على وحش البكسل
        PixelCreature pc = FindAnyObjectByType<PixelCreature>();
        Vector4 cr = L.pixelCreatures[0];
        while (cr.x - R.x > 4.5f) yield return null;
        int tries = 0;
        while (Get(pc, "cage") == null && tries++ < 4 && Gm.IsPlaying)
        {
            float x = (float)Get(pc, "x");
            yield return Rect(x - 0.45f, cr.z + 1.4f, x + 0.45f, cr.z + 2.3f);
            yield return Wait(1.2f);
        }
        // تكسير الطوب: خطك فوق الحفرة مضرب وجسر
        Vector4 bo = L.breakouts[0];
        while (bo.x - R.x > 3f) yield return null;
        yield return Draw(P(bo.x - 0.3f, bo.z + 0.15f), P(bo.y + 0.35f, bo.z + 0.15f));
    }

    // ٥٤ الكود
    IEnumerator CodeWorld()
    {
        Vector4 cl = L.commandLifts[0];
        Vector2 sc = new Vector2(cl.x - 3f, cl.y + 5f);
        // نستنى لين توقف رويدا على المنصة، وبعدين نبرمجها
        while (!(Gm.Rowaida.Held && Mathf.Abs(R.x - cl.x) < 0.6f)) yield return null;
        yield return Wait(0.6f);
        yield return Draw(P(sc.x - 0.6f, sc.y - 0.6f), P(sc.x - 0.6f, sc.y + 0.6f));   // فوق
        yield return Wait(0.3f);
        yield return Draw(P(sc.x - 0.1f, sc.y), P(sc.x + 1.1f, sc.y));                // يمين
        // الحشرة: دايرة حواليها
        BugCatch bug = FindAnyObjectByType<BugCatch>();
        Vector4 bc = L.bugCatches[0];
        while (bc.z - R.x > 6f) yield return null;
        int tries = 0;
        while ((float)Get(bug, "caughtT") < 0f && tries++ < 5 && Gm.IsPlaying)
        {
            Vector3 b = (Vector3)Get(bug, "bug");
            Vector3 g = (Vector3)Get(bug, "goal");
            Vector3 c = Vector3.MoveTowards(b, g, 0.35f);
            yield return Drawer.DrawAnimated(CirclePts(c, 1f, 18), 22f);
            yield return Wait(0.5f);
        }
        // حلقة التكرار: خط يقطعها
        Vector4 ld = L.loopDoors[0];
        while (ld.x - R.x > 5f) yield return null;
        yield return Draw(P(ld.x - 3f, ld.y + 4.6f), P(ld.x - 0.6f, ld.y + 4.6f));
    }

    static List<Vector3> CirclePts(Vector3 c, float r, int n)
    {
        var pts = new List<Vector3>();
        for (int i = 0; i <= n; i++)
        {
            float a = Mathf.PI * 2f * i / n + Mathf.PI * 0.5f;
            pts.Add(c + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f));
        }
        pts.Add(pts[1]);
        return pts;
    }

    // ٥٥ لعبة الأرقام
    IEnumerator NumbersWorld()
    {
        // بوابة الرقم: نفس عدد الخطوط بالمربع
        Vector4 tg = L.tallyGates[0];
        while (R.x < -3f) yield return null;
        for (int i = 0; i < (int)tg.z; i++)
            yield return Draw(P(tg.w - 0.8f + i * 0.55f, tg.y + 3.3f), P(tg.w - 0.8f + i * 0.55f, tg.y + 4.1f));
        // الميزان: نفس العدد دواير بالكفة اليمين
        Vector4 ns = L.numberScales[0];
        NumberScale scale = FindAnyObjectByType<NumberScale>();
        while (ns.x - R.x > 5f) yield return null;
        for (int i = 0; i < (int)ns.z; i++)
        {
            Vector3 pan = ((Transform)Get(scale, "panR")).position;
            yield return Circle(P(pan.x, pan.y + 1.4f), 0.45f, 16);
            yield return Wait(1f);
        }
        // الآلة الحاسبة: دايرة حول الجواب الصح (الزر الوسط)
        CalcRamp cr = FindAnyObjectByType<CalcRamp>();
        while (L.calculators[0].x - R.x > 8f) yield return null;
        var keys = (List<Vector3>)Get(cr, "keys");
        yield return Circle(keys[1], 0.75f, 18);
    }

    // ٥٦ الزعيم الأخير
    IEnumerator BossWorld()
    {
        StartCoroutine(Firewalls());
        StartCoroutine(Generic());
        foreach (PopupAd p in new List<PopupAd>(FindObjectsByType<PopupAd>(FindObjectsSortMode.None)))
            StartCoroutine(ClosePopup(p));
        Vector2 sv = L.saveButtons[0];
        while (sv.x - R.x > 5f) yield return null;
        yield return Circle(P(sv.x, sv.y + 3.3f), 0.95f, 18);
    }

    IEnumerator ClosePopup(PopupAd p)
    {
        while (p != null && Gm.IsPlaying)
        {
            if ((bool)Get(p, "shown") && !(bool)Get(p, "closed"))
            {
                Vector3 xb = (Vector3)Get(p, "xBtn");
                yield return Draw(xb + P(-0.35f, 0.35f), xb + P(0.35f, -0.35f));
                yield return Wait(0.5f);
            }
            yield return null;
        }
    }

    // جدار حماية (شكل مسكر) ورا رويدا لما يقرب الفيروس
    IEnumerator Firewalls()
    {
        VirusBoss v = FindAnyObjectByType<VirusBoss>();
        float last = -99f;
        while (Gm.IsPlaying && v != null)
        {
            float gap = R.x - v.transform.position.x;
            if (gap < 4.5f && Time.time - last > 4f && !Drawer.AutoDrawing)
            {
                last = Time.time;
                float x = R.x - 1.6f;
                yield return Rect(x - 0.4f, 0.3f, x + 0.4f, 1.9f);
            }
            yield return null;
        }
    }

    // ٥٧ بين الغيوم
    IEnumerator Clouds()
    {
        Vector4 cb = L.cloudBounces[0];
        while (cb.x - R.x > 4f) yield return null;
        yield return Draw(P(cb.x + 0.1f, cb.z + 0.15f), P(cb.y - 0.1f, cb.z + 0.15f));
        // مخدة للريح النعسانة جنب راسها
        Vector4 sw = L.sleepyWinds[0];
        while (sw.x - R.x > 3f) yield return null;
        yield return Oval(sw.w - 0.6f, sw.z + 3.1f, 0.75f, 0.42f);
        // خرفان تصير جسر
        Vector3 sb = L.sheepBridges[0];
        while (sb.x - R.x > 4f) yield return null;
        int slots = Mathf.CeilToInt((sb.y - sb.x) / 1.4f);
        for (int i = 0; i < slots; i++)
        {
            yield return Circle(P(sb.x + 0.7f + i * 1.3f, sb.z + 2.2f), 0.45f, 16);
            yield return Wait(0.4f);
        }
    }

    // ٥٨ سماء النجوم
    IEnumerator Stars()
    {
        Vector4 cs = L.constellations[0];
        float[] dy = { 0f, 0.7f, 0.25f, 1.1f, 0.5f };
        var knots = new List<Vector3>();
        for (int i = 0; i < dy.Length; i++)
            knots.Add(P(cs.x + 0.4f + i * (cs.y - cs.x - 0.8f) / (dy.Length - 1), cs.w + dy[i]));
        while (cs.x - R.x > 4f) yield return null;
        yield return Path(-99f, knots.ToArray());
        // القمر النايم
        Vector4 mf = L.moonFogs[0];
        while (mf.x - R.x > 4f) yield return null;
        yield return Draw(P(mf.w - 0.7f, mf.z + 6.2f), P(mf.w + 0.7f, mf.z + 6.2f));
        // فانوس فوق السلة
        Vector3 ll = L.lanternLifts[0];
        while (ll.x - R.x > 4f) yield return null;
        yield return Circle(P(ll.x, ll.y + 2.9f), 0.5f, 16);
    }

    // ٥٩ الكابوس والنور
    IEnumerator Nightmare()
    {
        StartCoroutine(Lamps());
        StartCoroutine(Generic());
        // ابتسامة للوحش
        Vector2 se = L.scaryEyes[0];
        while (R.x < se.x - 4.8f) yield return null;
        yield return Wait(0.6f);
        yield return Path(-99f, P(se.x - 0.8f, se.y + 2.1f), P(se.x, se.y + 1.5f), P(se.x + 0.8f, se.y + 2.1f));
        // المنبه الكبير يصحيها
        Vector2 aw = L.alarmWakes[0];
        while (aw.x - R.x > 5f) yield return null;
        yield return Draw(P(aw.x - 0.6f, aw.y + 4.1f), P(aw.x + 0.6f, aw.y + 4.1f));
    }

    // لمبات (أشكال مسكرة) ورا رويدا لما يقرب الظل
    IEnumerator Lamps()
    {
        float last = -99f;
        while (Gm.IsPlaying)
        {
            ShadowChase sh = FindAnyObjectByType<ShadowChase>();
            if (sh != null && R.x - sh.transform.position.x < 5f && Time.time - last > 3.5f && !Drawer.AutoDrawing)
            {
                last = Time.time;
                yield return Circle(P(R.x - 1.7f, 1.4f), 0.45f, 16);
            }
            yield return null;
        }
    }

    // ٦٠ الصفحة الأخيرة
    IEnumerator LastPageSolve()
    {
        // قطرات الحبر: القلم قرب يخلص، نرسم على القطرات شوي شوي وكل قطرة تعبيه
        Vector3 d = L.inkDrops;
        while (R.x < -4f) yield return null;
        for (int i = 0; i < 6; i++)
        {
            float u0 = Mathf.Max(0f, (i - 0.45f) / 5f), u1 = Mathf.Min(1f, (i + 0.45f) / 5f);
            var seg = new List<Vector3>();
            for (int k = 0; k <= 4; k++)
            {
                float u = Mathf.Lerp(u0, u1, k / 4f);
                seg.Add(P(Mathf.Lerp(d.x, d.y, u), d.z + Mathf.Sin(u * Mathf.PI) * 0.9f));
            }
            yield return DrawPath(seg, 9f);
            yield return Wait(0.35f);
        }
        // صور الذكريات: خط يمر على الثلاث صور
        Vector3 pb = L.photoBridge;
        while (pb.x - R.x > 4f) yield return null;
        yield return Path(-99f, P(pb.x + 0.3f, pb.z + 2.7f), P((pb.x + pb.y) * 0.5f, pb.z + 3.4f), P(pb.y - 0.3f, pb.z + 2.7f));
        // الصفحة اللي تنقلب: علامة كتاب وهي نايمة
        Vector3 tp = L.turningPage;
        TurningPage page = FindAnyObjectByType<TurningPage>();
        while (tp.x - R.x > 3.5f) yield return null;
        int tries = 0;
        while (!(bool)Get(page, "marked") && tries++ < 4 && Gm.IsPlaying)
        {
            float t0 = (float)Get(page, "t0");
            while (Mathf.Repeat(Time.time - t0, 4.6f) > 0.9f) yield return null;
            yield return Draw(P((tp.x + tp.y) * 0.5f, tp.z + 1.1f), P((tp.x + tp.y) * 0.5f, tp.z - 0.8f));
            yield return Wait(0.5f);
        }
        // طيارة ورق فوق المنصة
        Vector4 pp = L.paperPlane;
        while (pp.x - R.x > 4f) yield return null;
        yield return Oval(pp.x + 0.5f, pp.z + 2.4f, 0.9f, 0.4f);
        // الباب: نرسم باب بيت رويدا
        // نمشي على الإطار المنقط (التلميح) قبل ما توصل رويدا
        Vector3 door = L.door;
        // رويدا توقف وتطلع جملة التلميح، نستنى شوي وبعدين نرسم الباب من اليمين
        while (!(Gm.Rowaida.Held && R.x > door.x - 3f)) yield return null;
        yield return Wait(2.2f);
        yield return DrawPath(new List<Vector3> { P(door.x + 0.65f, door.y + 0.15f), P(door.x + 0.65f, door.y + 1.9f), P(door.x, door.y + 2.1f), P(door.x - 0.65f, door.y + 1.9f), P(door.x - 0.65f, door.y + 0.25f) }, 6f);
    }

    // ١٣ زيزو: نمسح رجال الثلج، ننط على ألواح الجليد، ونرسم الزلاجة
    IEnumerator Snow()
    {
        StartCoroutine(SnowmenEraser());
        foreach (float x in new[] { 3.5f, 7.9f, 12.3f, 16.7f, 21.1f })
            yield return JumpAt(x);
        // الزلاجة: على الخط المنقط لما توقف عند المحطة
        while (R.x < 31f) yield return null;
        var paths = HintPaths(out var colors);
        yield return DrawPath(paths[paths.Count - 1]);
    }

    IEnumerator SnowmenEraser()
    {
        while (Gm.IsPlaying)
        {
            foreach (ScribbleMonster m in FindObjectsByType<ScribbleMonster>(FindObjectsSortMode.None))
            {
                float dx = m.transform.position.x - R.x;
                if (dx > -1f && dx < 9f) { yield return Scribble(m); break; }
            }
            yield return null;
        }
    }

    // ١٤ الفضاء: مظلة صغيرة فوق كل نيزك جاي، سقف تحت الثقب الأسود، ونمسح الفضائيين
    IEnumerator Space()
    {
        StartCoroutine(MeteorShields());
        StartCoroutine(Generic());
        var paths = HintPaths(out var colors);
        yield return DrawHint(paths[0], colors[0], 3f);
    }

    IEnumerator MeteorShields()
    {
        var seen = new HashSet<Meteor>();
        while (Gm.IsPlaying)
        {
            foreach (Meteor m in FindObjectsByType<Meteor>(FindObjectsSortMode.None))
            {
                if (!seen.Add(m)) continue;
                // النيزك يطيح من فوق يمين بخط مايل (5 يمين، 13 فوق)
                Vector3 target = m.transform.position - new Vector3(5f, 13f, 0f);
                float h = 2.1f;
                float cx = target.x + h * 5f / 13f;
                // ننتظر لين يخلص أي رسم ثاني بسرعة
                while (Drawer.AutoDrawing) yield return null;
                if (m == null) continue;
                yield return Drawer.DrawAnimated(new List<Vector3> { P(cx - 0.75f, target.y + h), P(cx + 0.75f, target.y + h) }, 30f);
            }
            yield return null;
        }
    }

    // نرسم كل خطوط التلميح بالترتيب
    IEnumerator Hints(float lead = 2.5f)
    {
        var paths = HintPaths(out var colors);
        var order = new List<int>();
        for (int i = 0; i < paths.Count; i++) order.Add(i);
        order.Sort((a, b) => MinX(paths[a]).CompareTo(MinX(paths[b])));
        foreach (int i in order)
            yield return DrawHint(paths[i], colors[i], lead);
    }

    // ٩ الأرض الطائرة: جسر من قدام رويدا لمكان الأرضية الجاية لما توصلها
    IEnumerator Floaters()
    {
        var floaters = new List<FloatingPlatform>(FindObjectsByType<FloatingPlatform>(FindObjectsSortMode.None));
        var specs = new List<FloaterSpec>(L.floaters);
        specs.Sort((a, b) => a.centerX.CompareTo(b.centerX));
        var clockField = typeof(FloatingPlatform).GetField("clock", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        float clock = floaters.Count > 0 ? (float)clockField.GetValue(floaters[0]) : 0f;
        float clockStart = Time.time - clock;

        float supportRight = 4f;   // آخر الصفحة الأولى
        for (int i = 0; i <= specs.Count; i++)
        {
            // نستنى لين تقرب رويدا من آخر الأرضية اللي هي عليها
            while (true)
            {
                if (i > 0)
                {
                    FloaterSpec cur = specs[i - 1];
                    float t = floaters.Count > 0 ? (float)clockField.GetValue(floaters[0]) : Time.time - clockStart;
                    supportRight = cur.centerX + cur.amplitude * Mathf.Sin(t * Mathf.PI * 2f / cur.period + cur.phase) + cur.width * 0.5f;
                }
                if (supportRight - R.x < 2.6f) break;
                yield return null;
            }
            // طرف الأرضية اللي هي عليها لما توصل له (الأرضية تتحرك)، والخط يبدأ قبله بشوي
            float edgeSoon = supportRight;
            if (i > 0)
            {
                FloaterSpec cur = specs[i - 1];
                float tNow = (float)clockField.GetValue(floaters[0]);
                float tArr = tNow + Mathf.Max(0.3f, (supportRight - R.x) / 2.8f);
                edgeSoon = Mathf.Min(supportRight, cur.centerX + cur.amplitude * Mathf.Sin(tArr * Mathf.PI * 2f / cur.period + cur.phase) + cur.width * 0.5f);
            }
            float startX = Mathf.Max(R.x + 1.2f, Mathf.Min(edgeSoon - 0.5f, R.x + 1.8f));
            float targetLeft;
            if (i < specs.Count)
            {
                FloaterSpec next = specs[i];
                // متى توصل رويدا تقريبًا
                float t = floaters.Count > 0 ? (float)clockField.GetValue(floaters[0]) : Time.time - clockStart;
                float dist = next.centerX - next.width * 0.5f - R.x;
                float arrive = t + Mathf.Max(0.4f, dist / 3.6f);
                float nx = next.centerX + next.amplitude * Mathf.Sin(arrive * Mathf.PI * 2f / next.period + next.phase);
                targetLeft = nx - next.width * 0.5f + 1.2f;
            }
            else targetLeft = 30.6f;
            yield return DrawPath(new List<Vector3> { P(startX, 0.15f), P(targetLeft, 0.15f) }, 24f);
            // نستنى لين تعدي الخط
            while (R.x < targetLeft - 0.2f && Gm.IsPlaying) yield return null;
        }
    }

    // ١٠ الصفحة المقلوبة: جسور مقلوبة + طرق فوق البروزات
    IEnumerator UpsideDown()
    {
        StartCoroutine(EraseAhead());
        // الحفرة الأولى 4 → 7
        yield return BridgeGap(new Vector4(4f, 0f, 7f, 0f));
        // البروز الأول 9.8 → 10.8 (نازل لين -0.9)
        while (R.x < 7.3f) yield return null;
        yield return Draw(P(8.1f, -0.15f), P(9.7f, -1.1f), P(11.2f, -1.1f));
        // الحفر الباقية
        yield return BridgeGap(new Vector4(14f, 0f, 17f, 0.8f));
        yield return BridgeGap(new Vector4(24f, 0.8f, 27f, -0.6f));
        yield return BridgeGap(new Vector4(32f, -0.6f, 35.5f, 0f));
        // البروز الثاني 38.5 → 39.5
        while (R.x < 36.2f) yield return null;
        yield return Draw(P(36.9f, -0.15f), P(38.4f, -1.0f), P(39.9f, -1.0f));
    }

    // نمسح أي وحش قريب قدامها طول المرحلة
    IEnumerator EraseAhead(float range = 5.5f)
    {
        while (Gm.IsPlaying)
        {
            foreach (ScribbleMonster m in FindObjectsByType<ScribbleMonster>(FindObjectsSortMode.None))
            {
                float dx = m.transform.position.x - R.x;
                if (dx > -0.5f && dx < range && !Drawer.AutoDrawing) { yield return Scribble(m); break; }
            }
            yield return null;
        }
    }

    // ١١ الحبر المنسكب: سلم للصفحة العالية، وقارب بيضاوي في الحوض
    IEnumerator SpilledInk()
    {
        while (R.x < 0.3f) yield return null;
        yield return Draw(P(2.7f, 0.2f), P(6.4f, 1.5f));
        // القارب
        var pts = new List<Vector3>();
        Vector3 c = P(13.5f, -1.2f);
        for (int i = 0; i <= 22; i++)
        {
            float a = Mathf.PI * 2f * i / 22f + Mathf.PI;
            pts.Add(c + new Vector3(Mathf.Cos(a) * 2f, Mathf.Sin(a) * 0.6f, 0f));
        }
        pts.Add(pts[1]);
        yield return DrawPath(pts, 12f);
    }

    // ١٢ الصفحة المتلاشية: خط فوق كل قطعة تختفي قبل ما تختفي
    IEnumerator Vanishing()
    {
        StartCoroutine(Generic());   // الحفر العادية بين الصفحات
        var tiles = new List<Vector3>(L.vanishTiles);
        tiles.Sort((a, b) => a.x.CompareTo(b.x));
        foreach (Vector3 v in tiles)
        {
            while (v.x - R.x > v.z + 1.2f) yield return null;
            yield return Draw(P(v.x - 0.7f, 0.14f), P(v.y + 0.7f, 0.14f));
        }
    }
}
