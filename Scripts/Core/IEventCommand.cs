namespace MidnightMorgue.Core
{
    public interface IEventCommand
    {
        void ApplyEvent(MidnightMorgue.Core.EventType type);
    }
}