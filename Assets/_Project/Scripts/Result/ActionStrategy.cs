using System;

namespace ai.behaviourTree
{
    public class ActionStrategy : IStrategy
    {
        private readonly Action _action;

        public ActionStrategy(Action action)
        {
            _action = action;
        }
        public Node.Status Process()
        {
            _action();
            return Node.Status.Success;
        }

        public Node.Status Process(float deltaTime)
        {
            _action();
            return Node.Status.Success;
        }

        public void Reset()
        {
            
        }
    }
}