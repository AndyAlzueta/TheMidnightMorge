// ============================================================
//  ISceneTransitionEffect.cs
//  Contract for any visual transition played before / after
//  a scene load.  Implement this to add new effects (glitch,
//  static, VHS scanlines, etc.) without touching SceneLoader.
// ============================================================

using System.Threading.Tasks;

namespace MidnightMorgue.Core
{
    public interface ISceneTransitionEffect
    {
        /// <summary>
        /// Play the "enter" half of the transition (screen goes dark / obscured).
        /// Awaited before the async scene load begins.
        /// </summary>
        Task PlayOutAsync();   // current scene → black

        /// <summary>
        /// Play the "exit" half of the transition (screen reveals new scene).
        /// Awaited after the scene load is complete and activated.
        /// </summary>
        Task PlayInAsync();    // black → new scene
    }
}