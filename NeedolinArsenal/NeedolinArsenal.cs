using BepInEx;
using HarmonyLib;
using NeedolinArsenal.Helpers;
using Silksong.AssetHelper;
using System.Reflection;
using UnityEngine;

namespace NeedolinArsenal;

[BepInAutoPlugin(id: "io.github.danielstegink.needolinarsenal")]
[BepInDependency("io.github.danielstegink.customneedolin", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency(AssetHelperPlugin.Id)]
public partial class NeedolinArsenal : BaseUnityPlugin
{
    internal static NeedolinArsenal Instance { get; private set; }

    private void Awake()
    {
        // Put your initialization logic here
        Instance = this;

        // Load asset bundle
        string localPath = Assembly.GetExecutingAssembly().Location;
        string parentFolder = new System.IO.FileInfo(localPath).DirectoryName;
        AssetBundle musicBundle = AssetBundle.LoadFromFile(System.IO.Path.Combine(parentFolder, "assets/music"));

        // Load music files as AudioClips
        MusicToolHelper.shamisenClip = musicBundle.LoadAsset<AudioClip>("Sakura (Zambolino)");
        MusicToolHelper.countryClip = musicBundle.LoadAsset<AudioClip>("Desert West (Dagored)");
        MusicToolHelper.jazzClip = musicBundle.LoadAsset<AudioClip>("At Ease (Hazelwood)");
        MusicToolHelper.metalClip = musicBundle.LoadAsset<AudioClip>("Leader (Zambolino)");
        if (MusicToolHelper.shamisenClip == null)
        {
            Log("Audio clips not loaded successfully");
            return;
        }

        // Load assets from in-game bundles
        AssetManager.RequestAssets();

        // Load Harmony Patches
        Harmony harmony = new Harmony(Id);
        harmony.PatchAll();

        Log($"Plugin {Name} ({Id}) has loaded!");
    }

    void OnDestroy()
    {
        AssetManager.Unload();
    }

    /// <summary>
    /// Shared logger for the mod
    /// </summary>
    /// <param name="message"></param>
    internal void Log(string message)
    {
        Logger.LogInfo(message);
    }
}