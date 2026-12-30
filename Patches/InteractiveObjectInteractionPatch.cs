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
    public class InteractiveObjectInteractionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            MethodInfo? targetMethod = typeof(InteractionContextHelper).GetMethod(
                nameof(InteractionContextHelper.GetAvailableActions),
                BindingFlags.Public | BindingFlags.Static,
                null,
                [typeof(GamePlayerOwner), typeof(WorldInteractiveObject)],
                null);
            if (targetMethod == null)
            {
                throw new MissingMethodException("Cannot find target method");
            }

            return targetMethod;
        }

        [PatchPostfix]
        protected static void PatchPostfix(ref AvailableInteractionState __result, GamePlayerOwner owner, WorldInteractiveObject worldInteractiveObject)
        {
            // Ignore interactions from bots
            if (InteractionHelpers.IsInteractorABot(owner))
            {
                return;
            }

            if (OpenSesamePlugin.DebugMessagesEnabled.Value.HasFlag(OpenSesamePlugin.EDebugMessagesEnabled.DoorInteractions))
            {
                Singleton<LoggingUtil>.Instance.LogInfo("Checking available actions for object " + worldInteractiveObject.Id + "...");
            }

            if (!OpenSesamePlugin.FeaturesEnabled.Value.HasFlag(OpenSesamePlugin.EFeaturesEnabled.UnlockDoors))
            {
                return;
            }

            // Try to add the "Open Sesame" action to the door's context menu
            worldInteractiveObject.AddOpenSesameToActionList(ref __result, owner);
        }
    }
}
