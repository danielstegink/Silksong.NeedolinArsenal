using Silksong.AssetHelper.ManagedAssets;
using System.Collections.Generic;
using UnityEngine;

namespace NeedolinArsenal.Helpers
{
    /// <summary>
    /// Handles assets pulled from in-game bundles
    /// </summary>
    internal static class AssetManager
    {
        /// <summary>
        /// Stores GameObjects pulled from in-game asset bundles
        /// </summary>
        internal static Dictionary<string, ManagedAsset<GameObject>> gameObjects = new Dictionary<string, ManagedAsset<GameObject>>();

        /// <summary>
        /// Stores AudioClips pulled from in-game asset bundles
        /// </summary>
        internal static Dictionary<string, ManagedAsset<AudioClip>> audioClips = new Dictionary<string, ManagedAsset<AudioClip>>();

        /// <summary>
        /// Stores MusicCue pulled from in-game asset bundles
        /// </summary>
        internal static Dictionary<string, ManagedAsset<MusicCue>> musicCues = new Dictionary<string, ManagedAsset<MusicCue>>();

        /// <summary>
        /// Gets assets from bundles during the Awake step and stored them for later
        /// </summary>
        internal static void RequestAssets()
        {
            gameObjects.Add("pinstress", ManagedAsset<GameObject>.FromNonSceneAsset("Assets/Prefabs/Hornet Enemies/Pinstress CrossSlash.prefab",
                                                                                    "localpoolprefabs_assets_areaswamp"));
            gameObjects.Add("mirror", ManagedAsset<GameObject>.FromNonSceneAsset("Assets/Prefabs/Heroes/Effects/hero_dazzle_flash.prefab",
                                                                                    "localpoolprefabs_assets_shared"));
            audioClips.Add("trobbio", ManagedAsset<AudioClip>.FromNonSceneAsset("Assets/Audio/HornetMusic/Battle/H144-71 WIP Trobbio.wav",
                                                                                    "sfxstatic_assets_trobbio"));
            musicCues.Add("karmelita", ManagedAsset<MusicCue>.FromNonSceneAsset("Assets/Audio/MusicCues/Hunter Queen Carmelita.asset", 
                                                                                    "audiocuesdynamic_assets_areaant"));
        }

        /// <summary>
        /// Performs GC to prevent cache corruption
        /// </summary>
        internal static void Unload()
        {
            foreach (ManagedAsset<GameObject> gameObject in gameObjects.Values)
            {
                gameObject.Unload();
            }

            foreach (ManagedAsset<AudioClip> audioCLip in audioClips.Values)
            {
                audioCLip.Unload();
            }
        }
    }
}
