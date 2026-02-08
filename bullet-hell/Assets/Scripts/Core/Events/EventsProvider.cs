using Game.Domain.World;
using UnityEngine;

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

        public class WorldPlaneMovedEvent
        {
            public readonly Transform Target;
            public readonly Vector3 Position;

            public WorldPlaneMovedEvent(Transform target, Vector3 position)
            {
                Target = target;
                Position = position;
            }
        }

        public class CameraMovedEvent
        {
            public readonly UnityEngine.Camera CameraComponent;
            public readonly Vector3 Position;
            public readonly Quaternion Rotation;

            public CameraMovedEvent(UnityEngine.Camera camera, Vector3 position, Quaternion rotation)
            {
                CameraComponent = camera;
                Position = position;
                Rotation = rotation;
            }
        }
    }
}
