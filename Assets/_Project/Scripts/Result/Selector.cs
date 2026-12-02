using System;

namespace ai.behaviourTree
{
    public class Selector : CompositeNode
    {
        public Selector(string name) : base(name)
        {
        }

        public override Status Run(float deltaTime)
        {
            var result = _children[_childIndex].Run(deltaTime);
            switch (result)
            {
                case Status.Running:
                    return Status.Success;
                case Status.Success:
                    Reset();
                    return Status.Success;

                case Status.Failure:
                    _childIndex++;
                    if(_childIndex != _children.Count) return Status.Running;
                    Reset();
                    return Status.Failure;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public override void Reset()
        {
            _childIndex = 0;
        }
    }
}