# GitHub Copilot Instructions for Lord of the Rims - Men and Beasts (Continued)

Welcome to the GitHub Copilot instructions for the Lord of the Rims - Men and Beasts (Continued) mod. This guide will help you understand the mod's purpose, key features, coding patterns, and how to effectively use GitHub Copilot for development.

## Mod Overview and Purpose

**Mod Name:** Lord of the Rims - Men and Beasts (Continued)

**Author:** Jecrell

**Description:** This mod is an unofficial port of Jecrell's original Middle-earth-themed mod. It adds various factions, equipment, and supporting creatures of Middle-earth to the RimWorld game. The tech level has been lowered to Medieval, and backstories have been changed to tribal.

**Status:** This mod is not finished and currently only includes the Gondor faction and some beasts/monsters. It will be updated if the original team resumes work.

## Key Features and Systems

### Factions
- **Gondor:** The main faction included in the mod, featuring unique equipment and creatures.

### Equipment
- **Armors and Shields:** Various medieval-style armors and shields for different factions.
- **Weapons:** Medieval weapons for pawns to use in combat.

### Creatures
- **Beasts and Monsters:** Supporting creatures and monsters specific to the Middle-earth theme.

### Backstories
- **Tribal:** Backstories have been adapted to reflect a tribal setting.

## Coding Patterns and Conventions

### C# Code Structure
- **Mod Extensions:** Files like `ShieldPawnGeneratorProperties.cs` define custom properties and behaviors.
- **Patches:** Files in the `Patches` directory use Harmony patching to modify game behavior. For example, `Pawn_DropAndForbidEverything.cs` contains postfix patches for pawn actions.
- **HarmonyPatches.cs:** This file manages all Harmony patches and includes methods for injecting custom functionality into existing game code.

### XML Integration
- **Defs Files:** XML files in the `Defs` directory define various game entities such as `ThingDef`, `PawnKindDef`, and `BuildingDef`.
- **Example XML File:** `LotRM_GArmor.xml` defines armor items for the Gondor faction.

## Harmony Patching

Harmony patching is a crucial part of mod development in RimWorld. It allows you to modify or extend existing game code without modifying the original source files.

### Example Harmony Patch
csharp
public static class HarmonyPatches
{
    [HarmonyPatch(typeof(Pawn_EquipmentTracker), "MakeRoomFor")]
    public static class Pawn_EquipmentTracker_MakeRoomFor_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(Pawn_EquipmentTracker __instance, Thing eq, ref bool __result)
        {
            // Custom logic to handle equipment tracking
            Log.Message("Postfix patch applied to MakeRoomFor method");
        }
    }
}


### Key Points
- **Patch Location:** Patches are typically located in the `Patches` directory.
- **Patch Type:** Use `HarmonyPrefix`, `HarmonyPostfix`, or `HarmonyTranspiler` depending on where you want to inject your code.
- **Logging:** Add logging to verify that your patches are being applied correctly.

## Suggestions for Copilot

### General Tips
- **Start with Comments:** Provide detailed comments in your code to guide Copilot's suggestions.
- **Use XML Templates:** When creating new XML defs, use existing templates as a reference.
- **Review Patches:** Always review generated Harmony patches to ensure they meet your requirements.

### Specific Recommendations
- **XML Defs:** When creating new XML files, start with an existing def and modify it to fit your needs.
- **C# Logic:** When implementing new logic, use existing patterns from the `Patches` and `Mod Extensions` directories as a guide.
- **Debugging:** If Copilot generates code that causes issues, use the RimWorld log and Discord channel for support.

## Conclusion

The Lord of the Rims - Men and Beasts (Continued) mod offers a rich Middle-earth experience in RimWorld. By following these coding patterns and conventions, and utilizing GitHub Copilot effectively, you can contribute to or extend the functionality of this mod. Happy coding!

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

