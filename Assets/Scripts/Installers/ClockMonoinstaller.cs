using UnityEngine;
using Zenject;

public class ClockMonoinstaller : MonoInstaller
{
   [SerializeField] private ClockTimerController _clockTimerController;
   [SerializeField] private InputController _inputController;
   [SerializeField] private CanvasController _canvasController;
   public override void InstallBindings()
   {
      Container.BindInstance(_clockTimerController).AsSingle();
      Container.BindInstance(_inputController).AsSingle();
      Container.BindInstance(_canvasController).AsSingle();
   }
   
}
