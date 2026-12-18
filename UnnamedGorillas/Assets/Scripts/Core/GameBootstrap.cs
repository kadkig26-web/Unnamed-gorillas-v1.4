using System.Collections;
using UnityEngine;

public static class Boot
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Run()
    {
        if (Object.FindFirstObjectByType<GameBootstrap>() != null) return;
        GameObject go = new GameObject("UnnamedGorillas");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<GameBootstrap>();
    }
}

public class GameBootstrap : MonoBehaviour
{
    static readonly string[] Textures =
    {
        "wallpaper", "carpet", "ceiling", "tile", "schoolwall", "locker", "wood", "chalkboard",
        "rock", "rock2", "metal", "hazard", "concrete", "crate", "belt", "lobbywall"
    };

    IEnumerator Start()
    {
        Application.targetFrameRate = 72;
        QualitySettings.vSyncCount = 0;

        LocalPlayer player = LocalPlayer.Create();
        player.move.locked = true;
        LoadingScreen loading = LoadingScreen.Create(player.head);
        loading.SetProgress(0.03f);
        yield return null;

        // Microphone popup (voice chat). Must be answered before the voice recorder is created below.
        yield return MicPermission.Ask(loading);
        loading.SetProgress(0.05f);

        for (int i = 0; i < Textures.Length; i++)
        {
            TexGen.Get(Textures[i]);
            loading.SetProgress(0.05f + 0.35f * (i + 1) / Textures.Length);
            yield return null;
        }

        Gore.Prewarm();
        yield return null;

        NetManager net = gameObject.AddComponent<NetManager>();
        net.Connect();
        loading.SetProgress(0.5f);
        yield return null;

        LobbyInfo lobby = LobbyBuilder.Build();
        lobby.root.SetActive(false);
        loading.SetProgress(0.7f);
        yield return null;

        GameManager manager = gameObject.AddComponent<GameManager>();
        loading.SetProgress(0.8f);

        float t = 0f;
        while (t < 5f || (!net.Settled && t < 9f))
        {
            t += Time.unscaledDeltaTime;
            loading.SetProgress(Mathf.Max(0.8f, 0.8f + 0.2f * Mathf.Clamp01(t / 5f)) * (t < 5f || net.Settled ? 1f : 0.99f));
            yield return null;
        }

        loading.SetProgress(1f);
        yield return new WaitForSeconds(0.6f);
        loading.Finish();
        manager.Init(lobby);
    }
}
