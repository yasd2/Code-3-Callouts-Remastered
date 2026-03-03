using Rage;
using Rage.Native;
using static Stealth.Plugins.Code3Callouts.Common;

namespace Stealth.Plugins.Code3Callouts.Models.Peds
{

	internal class Suspect : PedBase
	{

		internal Suspect(string pName, Rage.Vector3 position, bool confirmedSuspect) : base(pName, PedType.Suspect, position)
        {
			if (confirmedSuspect == false) {
				this.Type = PedType.Unknown;
			}

            NativeFunction.Natives.SET_PED_COMBAT_ATTRIBUTES(this, 46, true);
            // BF_CanFightArmedPedsWhenNotArmed, is fighting armed peds instead of fleeing!
        }

        internal Suspect(string pName, Rage.Model model, Rage.Vector3 position, float heading, bool confirmedSuspect) : base(pName, PedType.Suspect, model, position, heading)
        {
			if (confirmedSuspect == false) {
				this.Type = PedType.Unknown;
			}

            NativeFunction.Natives.SET_PED_COMBAT_ATTRIBUTES(this, 46, true);
            // BF_CanFightArmedPedsWhenNotArmed, is fighting armed peds instead of fleeing!
        }

        protected internal Suspect(string pName, Rage.PoolHandle handle, bool confirmedSuspect) : base(pName, PedType.Suspect, handle)
        {
			if (confirmedSuspect == false) {
				this.Type = PedType.Unknown;
			}

            NativeFunction.Natives.SET_PED_COMBAT_ATTRIBUTES(this, 46, true);
            // BF_CanFightArmedPedsWhenNotArmed, is fighting armed peds instead of fleeing!
        }

    }

}