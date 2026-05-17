namespace MidnightMorgue.Core
{
    public interface IStagedReactable
    {
        void ApplyIntensity(int intensity);
        void OnExit();
    }
}