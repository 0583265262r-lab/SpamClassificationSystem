using SpamClassificationSystem.src.Interfaces;
using System;

namespace SpamClassificationSystem.src.Cli
{
    public class InteractiveMode : IAppMode
    {
        private readonly IModelBuilder _modelBuilder;
        private readonly IInteractiveRunner _interactiveRunner;

        public InteractiveMode(IModelBuilder modelBuilder, IInteractiveRunner interactiveRunner)
        {
            _modelBuilder = modelBuilder;
            _interactiveRunner = interactiveRunner;
        }

        public bool CanHandle(string[] args) => args.Length == 1;

        public void Run(string[] args)
        {
            var (model, featureColumns) = _modelBuilder.Build(args[0]);
            _interactiveRunner.Run(model, featureColumns);
        }
    }
}
