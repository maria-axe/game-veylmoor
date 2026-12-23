namespace Veylmoor.Interaction
{
    /// Qualquer objeto com que a Carol possa interagir.
    public interface IInteractable
    {
        string Prompt { get; }
        void Interact();
    }
}
