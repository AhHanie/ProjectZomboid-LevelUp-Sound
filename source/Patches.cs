using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SK_ProjectZomboid_LevelUp_Sound
{
    public static class Patches
    {
        [HarmonyPatch(typeof(SkillRecord), "DirtyAptitudes")]
        public static class DirtyAptitudes
        {
            public static void Prefix(out int __state, SkillRecord __instance)
            {
                __state = __instance.Level;
            }

            public static void Postfix(int __state, Pawn ___pawn, SkillRecord __instance)
            {
                if (!___pawn.IsFreeColonist)
                {
                    return;
                }

                // DirtyAptitudes can be called on the Create Character-screen if Biotech is used,
                // and either crashes or makes it impossible to move forward.
                // This causes the mod to try and display notifications for a colonist when not yet in a playable program state.
                if (Current.ProgramState == ProgramState.Entry)
                {
                    return;
                }

                if (__instance.Level > __state)
                {
                    var targetInfo = new TargetInfo(___pawn.Position, ___pawn.Map);
                    var soundInfo = SoundInfo.InMap(targetInfo);
                    SoundDefOf.PZLevelUp_LevelUpSound.PlayOneShot(soundInfo);
                }
            }
        }

        [HarmonyPatch(typeof(SkillRecord), nameof(SkillRecord.Learn))]
        public static class Learn
        {
            [HarmonyInfix(typeof(MoteMaker), nameof(MoteMaker.ThrowText), typeof(Vector3), typeof(Map), typeof(string), typeof(float))]
            public static void Postfix([HarmonyOuter] SkillRecord __instance)
            {
                var pawn = __instance.Pawn;
                if (!pawn.IsFreeColonist)
                {
                    return;
                }

                var targetInfo = new TargetInfo(pawn.Position, pawn.Map);
                var soundInfo = SoundInfo.InMap(targetInfo);
                SoundDefOf.PZLevelUp_LevelUpSound.PlayOneShot(soundInfo);
            }
        }
    }
}
