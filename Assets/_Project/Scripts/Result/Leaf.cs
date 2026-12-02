using System.Collections.Generic;

namespace ai.behaviourTree
{
    public class Leaf : Node
    {
        private readonly IStrategy _strategy;

        public override Status Run(float deltaTime) => _strategy.Process(deltaTime);
        

        public Leaf(string name, IStrategy strategy) : base(name)
        {
            _strategy = strategy;
        }

        public override void Reset() => _strategy.Reset();
        public override IEnumerable<Node> children => null;
    }
}