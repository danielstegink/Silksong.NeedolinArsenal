using DanielSteginkUtils.Helpers;
using DanielSteginkUtils.Utilities;
using GlobalEnums;
using GlobalSettings;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using Silksong.AssetHelper.ManagedAssets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using static TeamCherry.DebugMenu.DebugMenu;

namespace NeedolinArsenal.Helpers
{
    internal static class ArsenalEffects
    {
        #region Variables
        /// <summary>
        /// Tracks if the coroutine has started
        /// </summary>
        internal static bool isArsenalActive = false;

        /// <summary>
        /// Tracks if the coroutine should continue
        /// </summary>
        internal static bool continueArsenal = false;

        /// <summary>
        /// Stores the Voltvessel beam prefab for ease of reference
        /// </summary>
        private static GameObject? beamPrefab;
        #endregion

        /// <summary>
        /// Starts the arsenal, if it isn't already active
        /// </summary>
        internal static void StartArsenal()
        {
            if (!isArsenalActive &&
                MusicToolHelper.chosenTool != null)
            {
                isArsenalActive = true;
                continueArsenal = true;
                GameManager.instance.StartCoroutine(Arsenal());
            }
        }

        /// <summary>
        /// Runs a loop that triggers the effects of the chosen tool while the needolin is being played
        /// </summary>
        /// <returns></returns>
        private static IEnumerator Arsenal()
        {
            Stopwatch timer = Stopwatch.StartNew();
            while (continueArsenal)
            {
                if (GameManager.instance.isPaused)
                {
                    continue;
                }

                try
                {
                    float cooldownTime = GetCooldownTime(MusicToolHelper.chosenTool);
                    if (Gameplay.MusicianCharmTool.IsEquipped)
                    {
                        cooldownTime /= 1.2f;
                    }

                    if (timer.ElapsedMilliseconds >= cooldownTime)
                    {
                        switch (MusicToolHelper.chosenTool)
                        {
                            // Plasmium Phial - Give 1 lifeblood
                            case MusicTool.Lifeblood:
                                GainLifeblood();
                                break;
                            // Voltvessel - Spawn a volt beam at 1 of 5 locations
                            case MusicTool.Voltvessel:
                                SpawnVoltvesselBeam();
                                break;
                            // Wispfire Lantern - Spawn a wisp for a nearby enemy
                            case MusicTool.Lantern:
                                SpawnWisp();
                                break;
                            // Pin Badge - Produce a needle strike effect to damage nearby enemies
                            case MusicTool.PinBadge:
                                GameManager.instance.StartCoroutine(SpawnNeedleStrike());
                                break;
                            // Claw Mirror(s) - Produce a Claw Mirror effect to damage nearby enemies
                            case MusicTool.Trobbio1:
                            case MusicTool.Trobbio2:
                                GameManager.instance.StartCoroutine(SpawnFireworks());
                                break;
                            // Curveclaw - Throw a Curveclaw at nearby enemies
                            case MusicTool.Curveclaw:
                                SpawnCurveclaw(false);
                                break;
                            // Curvesickle - Throw a Curvesickle at nearby enemies
                            case MusicTool.Curvesickle:
                                SpawnCurveclaw(true);
                                break;
                            default: // Null
                                break;
                        }

                        timer = Stopwatch.StartNew();
                    }
                }
                catch (Exception ex)
                {
                    NeedolinArsenal.Instance.Log($"Error triggering effect: {ex.Message}\n{ex.StackTrace}");
                }

                yield return new WaitForSeconds(Time.deltaTime);
            }

            //NeedolinArsenal.Instance.Log("Stopping effects loop");
            isArsenalActive = false;
        }

        /// <summary>
        /// Gets the cooldown between effects
        /// </summary>
        /// <param name="tool"></param>
        /// <returns></returns>
        private static float GetCooldownTime(MusicTool? tool)
        {
            switch (tool)
            {
                case MusicTool.Lifeblood:
                    return 3000;
                case MusicTool.Trobbio2:
                    return 1600;
                case MusicTool.Trobbio1:
                    return 2000;
                case MusicTool.Lantern:
                case MusicTool.Curveclaw:
                case MusicTool.Curvesickle:
                    return 1500;
                default:
                    return 1000;
            }
        }

        #region Tool Effects
        /// <summary>
        /// Plasmium Phial coats the Needolin's Silk with Plasmium, allowing Hornet to gain Lifeblood masks
        /// </summary>
        private static void GainLifeblood()
        {
            if (PlayerData.instance.GetInt("healthBlue") < Constants.MAX_BLUE_HEALTH - 1)
            {
                EventRegister.SendEvent(EventRegisterEvents.AddBlueHealth);
            }
        }

        /// <summary>
        /// Voltvessel electrifies the Needolin's Silk, causing it to spawn Voltvessel beams
        /// </summary>
        private static void SpawnVoltvesselBeam()
        {
            if (beamPrefab == null)
            {
                // First get Lightning Rod from the Tools FSM
                PlayMakerFSM toolFsm = HeroController.instance.toolsFSM;
                FsmState voltvesselState = toolFsm.Fsm.GetState("LR Throw");
                SpawnProjectileV2 action = (SpawnProjectileV2)voltvesselState.Actions[4];
                GameObject lightningRod = action.Prefab.Value;

                // Then get the lightning beam from the rod's FSM
                PlayMakerFSM rodFsm = lightningRod.LocateMyFSM("Control");
                FsmState explodeState = rodFsm.Fsm.GetState("Explode");
                SpawnObjectFromGlobalPool action2 = (SpawnObjectFromGlobalPool)explodeState.Actions[0];
                beamPrefab = action2.gameObject.Value;
                beamPrefab.name = "NeedolinArsenal.VoltvesselBeam";
            }

            // Randomly spawn the beam in 1 of 5 locations
            int random = UnityEngine.Random.Range(-2, 3);
            Transform hcTransform = HeroController.instance.transform;
            Vector3 position = new Vector3()
            {
                x = hcTransform.position.x + (random * 5), // -10, -5, 0, 5, 10
                y = hcTransform.position.y,
                z = hcTransform.position.z
            };
            beamPrefab.Spawn(position);
        }

        /// <summary>
        /// Wispfire Lantern sets the Needolin's Silk alight, creating additional Wisps
        /// </summary>
        private static void SpawnWisp()
        {
            List<GameObject> nearbyEnemies = GetEnemy.GetEnemies(15f);
            if (nearbyEnemies.Count > 0)
            {
                // Get the Wisp prefab
                HeroWispLantern wispLantern = UnityEngine.Object.FindAnyObjectByType<HeroWispLantern>();
                GameObject prefab = ClassIntegrations.GetField<HeroWispLantern, GameObject>(wispLantern, "wispPrefab");

                // Make a duplicate of the Wisp and set it to target nearby enemy
                GameObject wisp = prefab.Spawn(HeroController.instance.transform);
                PlayMakerFSM fsm = wisp.GetComponent<PlayMakerFSM>();
                fsm.FsmVariables.FindFsmGameObject("Target").Value = nearbyEnemies.GetRandomElement();
                fsm.FsmVariables.FindFsmGameObject("Spawner").Value = wispLantern.gameObject;
            }
        }

        /// <summary>
        /// Pin Badge sharpens Hornet's Silk, turning the loose strands into blades that damage nearby enemies
        /// </summary>
        private static IEnumerator SpawnNeedleStrike()
        {
            // Verify the asset is not null
            if (!AssetManager.gameObjects.ContainsKey("pinstress"))
            {
                NeedolinArsenal.Instance.Log("Cross Slash asset not stored");
                yield break;
            }

            // Load the asset
            ManagedAsset<GameObject> needlePrefab = AssetManager.gameObjects["pinstress"];
            if (!needlePrefab.HasBeenLoaded)
            {
                yield return needlePrefab!.Load();
            }

            // Get a list of enemies within range
            List<GameObject> nearbyEnemies = GetEnemy.GetEnemies(15f);
            if (nearbyEnemies.Count > 0)
            {
                // Spawn Cross Slash on a random enemy's location
                Transform transform = nearbyEnemies.GetRandomElement().transform;
                GameObject tempNeedle = needlePrefab.InstantiateAsset();
                tempNeedle.name = "NeedolinArsenal.NeedleStrike";
                tempNeedle.transform.SetPositionX(transform.position.x);
                tempNeedle.transform.SetPositionY(transform.position.y);
                UnityEngine.Object.Destroy(tempNeedle.GetComponent<TestGameObjectActivator>());

                // Edit the new needle's damagers so they hit enemies, not the player
                GameObject damager1 = tempNeedle.transform.Find("Damager1").gameObject;
                damager1.layer = (int)PhysLayers.HERO_ATTACK;
                damager1.RemoveComponent<DamageHero>();
                damager1.AddComponent<NeedleStrikeDamage>();

                GameObject damager2 = tempNeedle.transform.Find("Damager2").gameObject;
                damager2.layer = (int)PhysLayers.HERO_ATTACK;
                damager2.RemoveComponent<DamageHero>();
                damager2.AddComponent<NeedleStrikeDamage>();
            }
        }

        /// <summary>
        /// Claw Mirror(s) produces firework clouds. The upgraded version spawns them more often.
        /// </summary>
        private static IEnumerator SpawnFireworks()
        {
            // Verify the asset is not null
            if (!AssetManager.gameObjects.ContainsKey("mirror"))
            {
                NeedolinArsenal.Instance.Log("Mirror asset not stored");
                yield break;
            }

            // Load the asset
            ManagedAsset<GameObject> mirrorPrefab = AssetManager.gameObjects["mirror"];
            if (!mirrorPrefab.HasBeenLoaded)
            {
                yield return mirrorPrefab!.Load();
            }

            // Get a list of enemies within range
            List<GameObject> nearbyEnemies = GetEnemy.GetEnemies(15f);
            if (nearbyEnemies.Count > 0)
            {
                // Spawn on a random enemy's location
                Transform transform = nearbyEnemies.GetRandomElement().transform;
                GameObject tempNeedle = mirrorPrefab.InstantiateAsset();
                tempNeedle.name = "NeedolinArsenal.TrobbioFirework";
                tempNeedle.transform.SetPositionX(transform.position.x);
                tempNeedle.transform.SetPositionY(transform.position.y);
                UnityEngine.Object.Destroy(tempNeedle.GetComponent<TestGameObjectActivator>());

                // Reduce damage dealt to about 50%
                GameObject trobbioFlash = tempNeedle.transform.Find("Trobbio_dazzle_flash").gameObject;
                GameObject damager = trobbioFlash.transform.Find("hero_dazzle_flash_damager").gameObject;
                DamageEnemies damageEnemies = damager.GetComponent<DamageEnemies>();
                damageEnemies.damageDealt /= 2;
            }
        }

        /// <summary>
        /// Curveclaw/sickle throws the given tool
        /// </summary>
        /// <param name="isUpgraded"></param>
        private static void SpawnCurveclaw(bool isUpgraded)
        {
            // Get a list of enemies within range
            List<GameObject> nearbyEnemies = GetEnemy.GetEnemies(15f);
            if (nearbyEnemies.Count > 0)
            {
                // Pick enemy at random
                Transform enemyTransform = nearbyEnemies.GetRandomElement().transform;

                // Get tool
                ToolItem tool = ToolItemManager.GetToolByName("Curve Claws");
                if (isUpgraded)
                {
                    tool = ToolItemManager.GetToolByName("Curve Claws Upgraded");
                }

                // Throw tool
                Transform heroTransform = HeroController.instance.transform;
                GameObject attack = tool.Usage.ThrowPrefab.Spawn(heroTransform.TransformPoint(Vector3.zero));
                attack.name = "NeedolinArsenal.CurveAttack";

                // Set tool direction
                bool goingLeft = attack.transform.localScale.x < 0;
                bool throwLeft = enemyTransform.GetPositionX() < heroTransform.GetPositionX();
                //NeedolinArsenal.Instance.Log($"Attack going left: {goingLeft}. Attack should go left: {throwLeft}");
                if (throwLeft != goingLeft)
                {
                    //NeedolinArsenal.Instance.Log("Flipping attack");
                    Vector3 scale = attack.transform.localScale;
                    scale.x *= -1f;
                    attack.transform.localScale = scale;
                }
            }
        }
        #endregion
    }
}