using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;
using DanielSteginkUtils.Utilities;

namespace NeedolinArsenal.Patches
{
    [HarmonyPatch(typeof(HealthManager), "TakeDamage")]
    public static class HealthManager_TakeDamage
    {
        [HarmonyPrefix]
        public static void Prefix(HealthManager __instance, ref HitInstance hitInstance)
        {
            //Transform transform = hitInstance.Source.transform;
            //List<string> sourceNames = new List<string>();
            //while (transform != null)
            //{
            //    sourceNames.Add(transform.gameObject.name);
            //    transform = transform.parent;
            //}
            //NeedolinArsenal.Instance.Log($"Damaged by {string.Join("/", sourceNames)}");

            Transform transform = hitInstance.Source.transform;
            transform = transform.parent;
            if (transform != null)
            {
                List<string> equippedTools = DanielSteginkUtils.Helpers.GetTools.GetEquippedTools();
                if (transform.gameObject != null && 
                    transform.gameObject.name.StartsWith("NeedolinArsenal.CurveAttack"))
                {
                    hitInstance.DamageDealt *= 3;
                    hitInstance.DamageDealt /= 5;

                    if (equippedTools.Contains("Fractured Mask"))
                    {
                        int damage = hitInstance.DamageDealt;
                        hitInstance.DamageDealt += Calculations.GetBonusInt(hitInstance.DamageDealt, 0.25f);
                        //NeedolinArsenal.Instance.Log($"Curve: {damage} -> {hitInstance.DamageDealt}");
                    }
                }
                else
                {
                    transform = transform.parent;
                    if (transform != null &&
                        transform.gameObject != null &&
                        transform.gameObject.name.StartsWith("NeedolinArsenal.VoltvesselBeam"))
                    {
                        if (equippedTools.Contains("Zap Imbuement"))
                        {
                            int damage = hitInstance.DamageDealt;
                            hitInstance.DamageDealt += Calculations.GetBonusInt(hitInstance.DamageDealt, 0.25f);
                            //NeedolinArsenal.Instance.Log($"Beam: {damage} -> {hitInstance.DamageDealt}");
                        }
                    }
                }

                
            }
        }
    }
}