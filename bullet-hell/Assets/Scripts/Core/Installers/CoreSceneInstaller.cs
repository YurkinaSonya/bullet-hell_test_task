using UnityEngine;
using Zenject;
using Game.Core.Events;
using Game.Core.Feature;
using Game.Core.World;
using Game.Services.World;

namespace Game.Core.Installers
{
    /// <summary>
    /// Defines scene-scoped bindings for MonoBehaviours in scene.
    /// </summary>
    public sealed class CoreSceneInstaller : MonoInstaller
    {
        [Header("World Bounds")]
        [SerializeField] private WorldBoundsAuthoring _worldBoundsAuthoring;

        [Header("Demo / Presentation")]
        [SerializeField] private MonoBehaviour[] _sceneServices;

        public override void InstallBindings()
        {
            //Bootstrapper for initializable in-game objects
            Container.BindInterfacesAndSelfTo<GameBootstrapper>()
                .AsSingle()
                .NonLazy();

            if (_worldBoundsAuthoring == null)
                throw new System.InvalidOperationException("World bounds are required. Assign WorldBoundsAuthoring in CoreSceneInstaller.");

            var boundsData = _worldBoundsAuthoring.CreateData();
            Container.BindInstance(boundsData)
                .AsSingle();

            Container.BindInterfacesAndSelfTo<WorldBoundsService>()
                .AsSingle();

            //in-scene services
            if (_sceneServices != null)
            {
                foreach (var service in _sceneServices)
                {
                    if (service == null) continue;

                    Container.BindInterfacesAndSelfTo(service.GetType())
                        .FromInstance(service)
                        .AsSingle();
                }

                foreach (var service in _sceneServices)
                {
                    if (service == null) continue;
                    Container.Inject(service);
                }
            }

            Container.BindInterfacesAndSelfTo<WorldInitializationPublisher>()
                .AsSingle()
                .NonLazy();
        }
    }
}
