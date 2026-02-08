using Game.Core;
using Game.Core.Events;
using Game.Core.Feature;
using Game.Domain.World;

namespace Game.Core.World
{
    /// <summary>
    /// Publishes a world-initialized event after bounds are ready.
    /// </summary>
    public sealed class WorldInitializationPublisher : IGameFeatureInitializable
    {
        private readonly IEventAggregator _eventAggregator;
        private readonly WorldBoundsData _bounds;

        public WorldInitializationPublisher(IEventAggregator eventAggregator, WorldBoundsData bounds)
        {
            _eventAggregator = eventAggregator;
            _bounds = bounds;
        }

        public void Initialize()
        {
            _eventAggregator.Publish(new EventsProvider.WorldInitializedEvent(_bounds));
        }
    }
}
