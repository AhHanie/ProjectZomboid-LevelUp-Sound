using RimWorld;
using Verse;

namespace SK_ProjectZomboid_LevelUp_Sound
{
    [DefOf]
    public class SoundDefOf
    {
        public static SoundDef PZLevelUp_LevelUpSound;

        static SoundDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(SoundDefOf));
        }
    }
}
