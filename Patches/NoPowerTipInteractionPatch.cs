using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.UI;
using SPTOpenSesame.Helpers;
using SPTOpenSesame.Utils;
using SPTushonka.Reflection.Patching;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SPTOpenSesame.Patches
{
    public class NoPowerTipInteractionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            MethodInfo? targetMethod = typeof(InteractionContextHelper).GetMethod(
                nameof(InteractionContextHelper.GetAvailableActions),
                BindingFlags.Public | BindingFlags.Static,
                null,
                [typeof(GamePlayerOwner), typeof(IInteractive)],
                null);
            if (targetMethod == null)
            {
                throw new MissingMethodException("Cannot find target method");
            }

            return targetMethod;
        }

        [PatchPostfix]
        protected static void PatchPostfix(ref AvailableInteractionState __result, IInteractive interactive)
        {
            if (!OpenSesamePlugin.FeaturesEnabled.Value.HasFlag(OpenSesamePlugin.EFeaturesEnabled.TurnOnPower))
            {
                return;
            }

            NoPowerTip? noPowerTip = interactive?.TryCast<NoPowerTip>();
            if (noPowerTip == null)
            {
                return;
            }

            // Try to add the "Turn On Power" action to the doors's context menu
            InteractionHelpers.AddTurnOnPowerToActionList(ref __result);
        }
    }
}
