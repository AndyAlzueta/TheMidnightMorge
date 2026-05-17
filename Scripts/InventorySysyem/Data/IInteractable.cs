namespace MidnightMorgue.Interaction
{
    public interface IInteractable
    {
        string GetPrompt();
        void Interact(UnityEngine.GameObject interactor);
        bool CanInteract { get; }
    }
}