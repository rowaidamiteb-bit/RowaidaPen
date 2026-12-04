using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEditor.SceneManagement;
using UnityEngine;

// فيديو جولة كاملة في اللعبة (للتسليم): الشعارات، القائمة، طريقة اللعب، الإعدادات، صندوق الأقلام،
// المتجر، الخريطة، قصة البداية، كل المراحل بالترتيب مع شاشة الفوز، وقصة النهاية.
// يتشغل بكتابة "video" (أو "video:3" لأول ٣ مراحل بس للتجربة) في Temp/claude_video_request.txt
// والفيديو ينحفظ في مجلد Recordings
[InitializeOnLoad]
public static class VideoTour
{
    const string RequestFile = "Temp/claude_video_request.txt";
    const string StatusFile = "Temp/ClaudeCaptures/video_status.txt";
    const string PendingKey = "VideoTour.Pending";
    const string LevelsKey = "VideoTour.Levels";
    public const string OutputBase = "Recordings/RowaidaPen_Gameplay";

    static RecorderController recorder;
    static readonly Stack<IEnumerator> steps = new Stack<IEnumerator>();

    static VideoTour()
    {
        EditorApplication.update += Update;
        EditorApplication.playModeStateChanged += OnPlayMode;
    }

    static void Status(string s)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(StatusFile));
        File.AppendAllText(StatusFile, System.DateTime.Now.ToString("HH:mm:ss") + " " + s + "\n");
    }

    static void Update()
    {
        if (!EditorApplication.isPlaying && File.Exists(RequestFile))
        {
            string req = File.ReadAllText(RequestFile).Trim();
            if (!req.StartsWith("video")) return;
            File.Delete(RequestFile);
            if (File.Exists(StatusFile)) File.Delete(StatusFile);
            int count = 0, from = 0;
            string arg = req.Contains(":") ? req.Substring(req.IndexOf(':') + 1) : "";
            // "video:5-7" = مراحل من 5 لين 7 بس (بدون الشعارات والقوائم) للتجربة
            if (arg.Contains("-")) { int.TryParse(arg.Split('-')[0], out from); int.TryParse(arg.Split('-')[1], out count); }
            else int.TryParse(arg, out count);
            SessionState.SetInt(LevelsKey, count);
            SessionState.SetInt("VideoTour.From", from);
            SessionState.SetBool(PendingKey, true);
            Lang.English = true;
            if (EditorSceneManager.GetActiveScene().path != "Assets/Scenes/Game.unity")
                EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
            PlayerSettings.runInBackground = true;
            Status("entering-play levels=" + (count == 0 ? "all" : count.ToString()));
            EditorApplication.isPlaying = true;
            return;
        }

        if (!EditorApplication.isPlaying || steps.Count == 0) return;
        try
        {
            // نمشي خطوات الجولة (كل خطوة ممكن تفتح خطوات أصغر داخلها)
            IEnumerator top = steps.Peek();
            if (top.MoveNext()) { if (top.Current is IEnumerator inner) steps.Push(inner); }
            else steps.Pop();
        }
        catch (System.Exception e)
        {
            Status("error " + e);
            steps.Clear();
            Finish();
        }
    }

    static void OnPlayMode(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(PendingKey, false))
        {
            SessionState.SetBool(PendingKey, false);
            StartRecording();
            steps.Clear();
            steps.Push(Tour(SessionState.GetInt(LevelsKey, 0)));
        }
        if (change == PlayModeStateChange.ExitingPlayMode && recorder != null && recorder.IsRecording())
        {
            recorder.StopRecording();
            recorder = null;
            Status("stopped-on-exit");
        }
    }

    static void StartRecording()
    {
        Directory.CreateDirectory("Recordings");
        var controllerSettings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
        movie.name = "Tour";
        movie.Enabled = true;
        movie.EncoderSettings = new CoreEncoderSettings
        {
            Codec = CoreEncoderSettings.OutputCodec.MP4,
            EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.Medium,
        };
        movie.CaptureAudio = true;
        movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = 1920, OutputHeight = 1080 };
        movie.OutputFile = OutputBase;
        controllerSettings.AddRecorderSettings(movie);
        controllerSettings.SetRecordModeToManual();
        controllerSettings.FrameRate = 30f;
        controllerSettings.FrameRatePlayback = FrameRatePlayback.Constant;
        controllerSettings.CapFrameRate = true;
        recorder = new RecorderController(controllerSettings);
        recorder.PrepareRecording();
        recorder.StartRecording();
        Status("recording");
    }

    static void Finish()
    {
        if (recorder != null && recorder.IsRecording()) recorder.StopRecording();
        recorder = null;
        Status("saved");
        // نعطي الملف وقت ينحفظ قبل ما نطلع من اللعب
        double at = EditorApplication.timeSinceStartup + 6.0;
        EditorApplication.CallbackFunction wait = null;
        wait = () =>
        {
            if (EditorApplication.timeSinceStartup < at) return;
            EditorApplication.update -= wait;
            Status("done");
            EditorApplication.isPlaying = false;
        };
        EditorApplication.update += wait;
    }

    // ---------- الجولة ----------

    static float Now => Time.unscaledTime;

    static IEnumerator Wait(float seconds)
    {
        float end = Now + seconds;
        while (Now < end) yield return null;
    }

    static IEnumerator WaitUntil(System.Func<bool> done, float max)
    {
        float end = Now + max;
        while (!done() && Now < end) yield return null;
    }

    static MenuUI Menu => Object.FindAnyObjectByType<MenuUI>();
    static GameManager Gm => GameManager.Instance;

    static IEnumerator Tour(int levelCount)
    {
        yield return Wait(0.5f);
        int fromLevel = SessionState.GetInt("VideoTour.From", 0);
        if (fromLevel > 0)
        {
            SplashLogos.Skip = true;
            yield return Wait(2f);
            if (Gm.GetComponent<AutoSolver>() == null) Gm.gameObject.AddComponent<AutoSolver>();
            for (int i = fromLevel - 1; i < levelCount; i++) yield return PlayLevel(i, i == Levels.All.Count - 1);
            yield return Wait(2f);
            Finish();
            yield break;
        }
        // الشعارات من أولها (عشان الفيديو يبدأ معها)
        var oldSplash = GameObject.Find("Splash Logos");
        if (oldSplash != null) Object.Destroy(oldSplash);
        SplashLogos.Skip = false;
        bool splashDone = false;
        SplashLogos.Play(() => splashDone = true);
        yield return WaitUntil(() => splashDone, 20f);
        Status("splash-done");

        // القائمة الرئيسية
        yield return Wait(4f);

        // طريقة اللعب: كل البطاقات
        Menu.ShowHowTo(null);
        for (int p = 0; p < 5; p++)
        {
            Menu.SetHowToPage(p);
            yield return Wait(4f);
        }
        Menu.HideAll();
        Menu.ShowTitle();
        yield return Wait(1.5f);

        // الإعدادات
        Menu.ShowSettings(null);
        yield return Wait(5f);
        Menu.ShowTitle();
        yield return Wait(1.2f);

        // صندوق الأقلام
        Menu.ShowPencil();
        yield return Wait(4f);
        Menu.ShowTitle();
        yield return Wait(1.2f);

        // المتجر
        Menu.ShowShop(null);
        yield return Wait(4f);
        Menu.ShowTitle();
        yield return Wait(1.2f);

        // خريطة المراحل
        Menu.ShowLevels(false);
        yield return Wait(5f);
        Status("menus-done");

        // قصة البداية
        Menu.HideAll();
        typeof(GameManager).GetMethod("StartIntro", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(Gm, null);
        yield return Wait(1f);
        yield return WaitUntil(() => Object.FindAnyObjectByType<IntroCutscene>() == null, 240f);
        Status("intro-done");

        if (Gm.GetComponent<AutoSolver>() == null) Gm.gameObject.AddComponent<AutoSolver>();
        int total = Levels.All.Count;
        int last = levelCount > 0 ? Mathf.Min(levelCount, total) : total;
        for (int i = 0; i < last; i++)
            yield return PlayLevel(i, i == total - 1);

        yield return Wait(4f);
        Finish();
    }

    static IEnumerator PlayLevel(int i, bool finalLevel)
    {
        if (!(Gm.LevelIndex == i && Gm.IsPlaying))
        {
            var menu = Menu;
            menu.Transition(() => { menu.HideAll(); Gm.LoadLevel(i); });
            yield return Wait(1f);
        }
        // اسم المرحلة وتعليماتها
        yield return Wait(2.5f);

        // مرة وحدة: نوري قائمة الإيقاف (فيها الإعدادات والرجوع)
        if (i == 1)
        {
            typeof(GameManager).GetMethod("Pause", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null, System.Type.EmptyTypes, null).Invoke(Gm, null);
            yield return Wait(3.5f);
            Gm.Resume();
            yield return Wait(0.8f);
        }

        // لعب حقيقي: اللاعب الآلي يرسم الحلول، ونستنى لين توصل رويدا الباب
        float start = Now;
        while (Now - start < 240f)
        {
            if (!Gm.IsPlaying && !Gm.Paused && Gm.Hearts > 0 && Gm.LevelIndex == i) break;
            yield return null;
        }
        if (Gm.IsPlaying)
        {
            // احتياط بس لو علقت (ما يصير عادة)
            Status("level " + (i + 1) + " STUCK, finishing");
            Gm.OnRowaidaReachedDoor();
        }
        Status("level " + (i + 1) + " won t=" + (Now - start).ToString("0") + " falls=" + AutoSolver.Falls);

        if (finalLevel)
        {
            // الصفحة الأخيرة: قصة النهاية وبعدها القائمة
            yield return WaitUntil(() => Object.FindAnyObjectByType<EndingCutscene>() != null, 8f);
            yield return WaitUntil(() => Object.FindAnyObjectByType<EndingCutscene>() == null, 300f);
            Status("ending-done");
            yield break;
        }
        // احتفال ← إعلان ← شاشة الفوز
        yield return Wait(1.4f);
        yield return WaitUntil(() => Object.FindAnyObjectByType<EditorAdPreview>() == null, 6f);
        yield return Wait(3f);
    }

    static void Teleport(float fraction)
    {
        var lvl = Gm.CurrentLevel;
        if (lvl == null || Gm.Rowaida == null) return;
        float x = Mathf.Lerp(1f, lvl.door.x - 1f, fraction);
        float top = 0f;
        foreach (Block b in lvl.blocks)
            if (Mathf.Abs(x - b.center.x) < b.size.x * 0.5f) top = Mathf.Max(top, b.center.y + b.size.y * 0.5f);
        Gm.Rowaida.Respawn(new Vector3(x, top + 1.2f, 0f));
    }
}
