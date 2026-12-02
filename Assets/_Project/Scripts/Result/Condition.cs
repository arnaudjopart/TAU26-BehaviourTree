using System;

namespace ai.behaviourTree
{
    public class Condition : IStrategy
    {
        private readonly Func<bool> _predicate;
        public Condition(Func<bool> predicate)
        {
            _predicate = predicate;
        }

        public Node.Status Process(float deltaTime)
        {
            return _predicate() ? Node.Status.Success : Node.Status.Failure;
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }
    }
}