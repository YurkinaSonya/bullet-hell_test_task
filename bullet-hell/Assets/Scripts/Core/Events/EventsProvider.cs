using Game.Domain.World;

namespace Game.Core.Events
{
    /// <summary>
    /// Specific container of event-like classes for EventAggregator.
    /// There defines this classes as basical containers of data, 
    /// transferring cross parts of system by events.
    /// </summary>
    public static class EventsProvider
    {
        public class CloseAllPopupsEvent
        {

        }

        public class OpenScreenEvent
        {
            public Enums.GameStage Stage;
            public OpenScreenEvent(Enums.GameStage stage)
            {
                Stage = stage;
            }
        }

        public class ChangeBlurEvent
        {
            public readonly bool IsActive;
            public ChangeBlurEvent(bool isActive)
            {
                IsActive = isActive;
            }
        }

        public class WorldInitializedEvent
        {
            public readonly WorldBoundsData Bounds;

            public WorldInitializedEvent(WorldBoundsData bounds)
            {
                Bounds = bounds;
            }
        }
    }
}
