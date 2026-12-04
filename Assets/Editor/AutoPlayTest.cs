using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// تجربة اللاعب الآلي (AutoSolver) على مراحل: "solve:5-9" أو "solve:5-9:x2:shots"
// في Temp/claude_solve_request.txt، والنتيجة في Temp/ClaudeCaptures/solve_status.txt
[InitializeOnLoad]
public static class AutoPlayTest
{
    const string RequestFile = "Temp/claude_solve_request.txt";
    const string StatusFile = "Temp/AutoPlay/solve_status.txt";
    const string ShotDir = "Temp/AutoPlay/shots";
    const string PendingKey = "AutoPlayTest.Pending";

    static int from, to, current;
    static float speed = 1f;
    static bool shots, running, cap, fine;
    static float levelStart, nextShot, wonAt = -1f, menuWait;
    static int startFalls;

    static AutoPlayTest()
    {
        EditorApplication.update += Update;
        EditorApplication.playModeStateChanged += c =>
        {
            if (c == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(PendingKey, false))
            {
                SessionState.SetBool(PendingKey, false);
                string req = SessionState.GetString("AutoPlayTest.Req", "");
                Parse(req);
                running = true;
                current = -1;
                menuWait = Time.realtimeSinceStartup + 1.5f;
            }
            if (c == PlayModeStateChange.ExitingPlayMode) running = false;
        };
    }

    static void Parse(string req)
    {
        string[] p = req.Split(':');
        string[] r = p[1].Split('-');
        from = int.Parse(r[0]);
        to = r.Length > 1 ? int.Parse(r[1]) : from;
        speed = 1f; shots = false; cap = false; fine = false;
        for (int i = 2; i < p.Length; i++)
        {
            if (p[i] == "shots") shots = true;
            if (p[i] == "cap") cap = true;
            if (p[i] == "fine") fine = true;
            if (p[i].StartsWith("x")) float.TryParse(p[i].Substring(1), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out speed);
        }
    }

    static void Log(string s)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(StatusFile));
        File.AppendAllText(StatusFile, System.DateTime.Now.ToString("HH:mm:ss") + " " + s + "\n");
    }

    static void Update()
    {
        if (!EditorApplication.isPlaying && File.Exists(RequestFile))
        {
            string req = File.ReadAllText(RequestFile).Trim();
            if (!req.StartsWith("solve")) return;
            File.Delete(RequestFile);
            if (File.Exists(StatusFile)) File.Delete(StatusFile);
            if (Directory.Exists(ShotDir)) foreach (string f in Directory.GetFiles(ShotDir)) { try { File.Delete(f); } catch { } }
            SessionState.SetString("AutoPlayTest.Req", req);
            SessionState.SetBool(PendingKey, true);
            Lang.English = true;
            if (EditorSceneManager.GetActiveScene().path != "Assets/Scenes/Game.unity")
                EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
            PlayerSettings.runInBackground = true;
            SplashLogos.Skip = true;
            Log("start " + req);
            EditorApplication.isPlaying = true;
            return;
        }
        if (!running || !EditorApplication.isPlaying) return;
        var gm = GameManager.Instance;
        if (gm == null || Time.realtimeSinceStartup < menuWait) return;

        try { Tick(gm); }
        catch (System.Exception e) { Log("error " + e); running = false; EditorApplication.isPlaying = false; }
    }

    static bool loaded;

    static void StartLevel(GameManager gm, int n)
    {
        current = n;
        loaded = false;
        if (gm.GetComponent<AutoSolver>() == null) gm.gameObject.AddComponent<AutoSolver>();
        // نحمّل المرحلة من داخل حلقة اللعبة (مثل زر "التالي") عشان المرحلة القديمة تنحذف صح
        var menu = gm.Menu;
        menu.Transition(() =>
        {
            menu.HideAll();
            gm.LoadLevel(n - 1);
            Time.timeScale = speed;
            if (cap) Time.captureFramerate = 30;
            levelStart = Time.time;
            nextShot = Time.time + 1f;
            wonAt = -1f;
            startFalls = AutoSolver.Falls;
            loaded = true;
        });
    }

    static void Tick(GameManager gm)
    {
        if (current < 0) { StartLevel(gm, from); return; }
        if (!loaded || gm.LevelIndex != current - 1) return;

        float t = Time.time - levelStart;
        if (shots && Time.time >= nextShot && gm.IsPlaying)
        {
            nextShot = Time.time + (fine ? 0.4f : 1.5f) * speed;
            Shot(current, t);
        }

        if (wonAt < 0f)
        {
            if (!gm.IsPlaying)
            {
                bool won = gm.Hearts > 0 && !gm.Paused && t > 3f;
                Log("L" + current + (won ? " WON" : " FAIL(hearts=" + gm.Hearts + " paused=" + gm.Paused + ")") + " t=" + t.ToString("0.0") + " falls=" + (AutoSolver.Falls - startFalls)
                    + " x=" + gm.Rowaida.transform.position.x.ToString("0.0"));
                wonAt = Time.realtimeSinceStartup;
            }
            else if (t > 150f)
            {
                Log("L" + current + " TIMEOUT x=" + gm.Rowaida.transform.position.x.ToString("0.0") + " falls=" + (AutoSolver.Falls - startFalls));
                wonAt = Time.realtimeSinceStartup;
            }
            return;
        }

        // نستنى الإعلان وشاشة الفوز مثل اللعب الحقيقي
        if (Time.realtimeSinceStartup - wonAt < 2.5f || Object.FindAnyObjectByType<EditorAdPreview>() != null && Time.realtimeSinceStartup - wonAt < 8f) return;
        if (current >= to)
        {
            Log("done");
            running = false;
            EditorApplication.isPlaying = false;
            return;
        }
        StartLevel(gm, current + 1);
    }

    static void Shot(int level, float t)
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Directory.CreateDirectory(ShotDir);
        var rt = new RenderTexture(960, 540, 24, RenderTextureFormat.ARGB32);
        RenderTexture prev = cam.targetTexture;
        cam.targetTexture = rt;
        cam.Render();
        cam.targetTexture = prev;
        RenderTexture prevActive = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = prevActive;
        File.WriteAllBytes(Path.Combine(ShotDir, "L" + level.ToString("00") + "_" + t.ToString("000.0") + ".jpg"), tex.EncodeToJPG(70));
        Object.DestroyImmediate(tex);
        rt.Release();
        Object.DestroyImmediate(rt);
    }
}
