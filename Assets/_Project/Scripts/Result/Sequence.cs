using System;
using System.Collections.Generic;

namespace ai.behaviourTree
{
    public class Sequence : CompositeNode
    {
        public Sequence(string name) : base(name)
        {
            _children = new List<Node>();
        }

        public override Status Run(float deltaTime)
        {
            if (_children.Count <= _childIndex)
            {
                Reset();
                return Status.Success;
            }
            switch (_children[_childIndex].Run(deltaTime))
            {
                case Status.Running:
                    return Status.Running;
                case Status.Success:
                    _childIndex++;
                    if (_childIndex != _children.Count) return Status.Running;
                    Reset();
                    return Status.Success;
                case Status.Failure:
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