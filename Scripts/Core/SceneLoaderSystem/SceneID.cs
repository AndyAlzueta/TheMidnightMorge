// ============================================================
//  SceneID.cs
//  Single source of truth for every scene name in the project.
//  Update these strings whenever you rename a scene in Unity.
//  Add new entries here before adding the scene to Build Profile.
// ============================================================

namespace MidnightMorgue.Core
{
    public static class SceneID
    {


        // ── UI / Flow ─────────────────────────────────────────────
        public const string TitleScreen = "TitleScreen";
        public const string CharacterSelect = "CharacterSelect";

        // ── Gameplay ──────────────────────────────────────────────
        // Add one entry per in-game scene as the project grows.
        public const string MorgueLevel = "MorgueLevel";

        // ── Endings ───────────────────────────────────────────────
        public const string EndEscape = "EndEscape";   // Desenlace 1: psychiatric ward
        public const string EndCapture = "EndCapture";  // Desenlace 2: cremation
    }
}