using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;

namespace AR_PawnShields;

// Code copied between JecsTools and PawnShields - keep them in sync!
public static class HarmonyExtensions
{
    public static void SafeInsertRange(this List<CodeInstruction> instructions, int insertionIndex,
        IEnumerable<CodeInstruction> newInstructions,
        IEnumerable<Label> labelsToTransfer = null, IEnumerable<ExceptionBlock> blocksToTransfer = null)
    {
        var origInstruction = instructions[insertionIndex];
        instructions.InsertRange(insertionIndex, newInstructions);
        instructions[insertionIndex].TransferLabelsAndBlocksFrom(origInstruction, labelsToTransfer, blocksToTransfer);
    }

    extension(CodeInstruction instruction)
    {
        private void TransferLabelsAndBlocksFrom(CodeInstruction otherInstruction,
            IEnumerable<Label> labelsToTransfer = null, IEnumerable<ExceptionBlock> blocksToTransfer = null)
        {
            instruction.labels.AddRange(labelsToTransfer == null
                ? otherInstruction.labels.PopAll()
                : labelsToTransfer.Where(otherInstruction.labels.Remove));

            instruction.blocks.AddRange(blocksToTransfer == null
                ? otherInstruction.blocks.PopAll()
                : blocksToTransfer.Where(otherInstruction.blocks.Remove));
        }

        public bool IsBrfalse()
        {
            return instruction.opcode == OpCodes.Brfalse_S || instruction.opcode == OpCodes.Brfalse;
        }
    }
}