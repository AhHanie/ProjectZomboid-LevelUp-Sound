using HarmonyLib;
using Verse;

namespace SK_ProjectZomboid_LevelUp_Sound
{
    public class Mod : Verse.Mod
    {
        private static Harmony instance;
        public Mod(ModContentPack content)
            : base(content)
        {
            instance = new Harmony("sk.pzlvlsound");
            LongEventHandler.QueueLongEvent(Init, "Sk.ProjectZomboid_LevelUp_Sound.Init", doAsynchronously: true, null);
        }

        public static void Init()
        {
            instance.PatchAll();
        }
    }
}
