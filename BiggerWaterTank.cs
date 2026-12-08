using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace BiggerWaterTank
{
    public sealed class ModEntry : IMod
    {
        private const string PatchOwner = "bigger_water_tank_100l";
        private const int OriginalLimitMl = WaterTankHelper.MAX_ML;
        private const int NewLimitMl = 100_000;

        private Harmony harmony;
        private ModLog log;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
        }

        public void OnEnable()
        {
            if (harmony != null)
                return;

            var pending = new Harmony(PatchOwner);
            try
            {
                var tankHelper = typeof(WaterTankHelper);
                var canUpgrade = ModReflect.Target(
                    tankHelper, nameof(WaterTankHelper.CanUpgrade), new[] { typeof(GameItem) });
                var upgrade = ModReflect.Target(
                    tankHelper, nameof(WaterTankHelper.Upgrade), new[] { typeof(GameItem), typeof(GameItem) });
                var transpiler = new HarmonyMethod(
                    ((Func<IEnumerable<CodeInstruction>, MethodBase, IEnumerable<CodeInstruction>>)ReplaceLimit).Method);

                pending.Patch(canUpgrade, transpiler: transpiler);
                pending.Patch(upgrade, transpiler: transpiler);
                harmony = pending;
            }
            catch (Exception error)
            {
                pending.UnpatchAll(PatchOwner);
                log.Error("Could not apply the 100 L water tank limit: " + error);
                throw;
            }
        }

        public void OnDisable()
        {
            harmony?.UnpatchAll(PatchOwner);
            harmony = null;
        }

        private static IEnumerable<CodeInstruction> ReplaceLimit(
            IEnumerable<CodeInstruction> instructions, MethodBase original)
        {
            var body = new List<CodeInstruction>(instructions);
            CodeInstruction limit = null;
            foreach (var instruction in body)
            {
                if (!(instruction.operand is int) || !instruction.LoadsConstant((long)OriginalLimitMl))
                    continue;

                if (limit != null)
                    throw new InvalidOperationException("Multiple water tank limits found in " + original.Name);

                limit = instruction;
            }

            if (limit == null)
                throw new InvalidOperationException("Water tank limit missing in " + original.Name);

            limit.operand = NewLimitMl;
            return body;
        }
    }
}
