using System;
using System.Collections.Generic;
using UnityEngine;

namespace exo.behaviourTree
{
    public class BehaviourTree : Node
    {
        Node _root;

        public BehaviourTree(string name, Node root) : base(name)
        {
            _root = root;
        }

        public void Add(Sequence testSequence)
        {
            _root = testSequence;
        }
        
        public override State Process(float deltaTime)
        {
            return Process(deltaTime);
        }

        public override void Reset()
        {
        }
    }

    public abstract class Node
    {
        private readonly string _name;

        public enum State
        {
            Running,
            Success,
            Failure
        }

        protected Node(string name)
        {
             _name = name;
        }
    

        public abstract State Process(float deltaTime);
        public abstract void Reset();
    }

    public abstract class CompositeNode : Node
    {
        protected int _childIndex;
        protected List<Node> _children;

        protected CompositeNode(string name) : base(name)
        {
            _children =  new List<Node>();
        }
        
        public void AddChild(Node child)
        {
            _children.Add(child);
        }

        public override void Reset()
        {
            _childIndex = 0;
            //foreach (var child in _children) child.Reset();
        }
    }

    public class Sequence : CompositeNode
    {
        
        public Sequence(string name) : base(name)
        {
        }

        public override State Process(float deltaTime)
        {
            if(_childIndex >= _children.Count)
            {
                Reset();
                return State.Success;
            }
            
            switch(_children[_childIndex].Process(deltaTime))
            {
                case State.Success:
                    _childIndex++;
                    if (_childIndex < _children.Count) return State.Running;
                    Reset();
                    return State.Success;
                case State.Running:
                    return State.Running;
                case State.Failure:
                    Reset();
                    return State.Failure;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
    }

    public class Selector : CompositeNode
    {
        public Selector(string name) : base(name)
        {
        }

        public override State Process(float deltaTime)
        {
            if(_childIndex >= _children.Count)
            {
                Reset();
                return State.Success;
            }
            
            switch(_children[_childIndex].Process(deltaTime))
            {
                case State.Success:
                    Reset();
                    return State.Success;
                case State.Running:
                    return State.Running;
                case State.Failure:
                    _childIndex++;
                    if (_childIndex < _children.Count) return State.Running;
                    Reset();
                    return State.Failure;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public class Leaf : Node
    {
        private readonly IStrategy _strategy;
        public Leaf(string name, IStrategy strategy) : base(name)
        {
            _strategy = strategy;
        }

        public override State Process(float deltaTime)
        {
            switch (_strategy.Process(deltaTime))
            {
                case State.Running:
                    return State.Running;
                case State.Success:
                    Reset();
                    return State.Success;
                case State.Failure:
                    Reset();
                    return State.Failure;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        public override void Reset() => _strategy.Reset();
    }
    public interface IStrategy
    {
        Node.State Process(float deltaTime);
        void Reset();
    }

    public class DebugLogStrategy : IStrategy
    {
        private readonly string _text;

        public Node.State Process(float deltaTime)
        {
            Debug.Log(_text);
            return Node.State.Success;
        }

        public DebugLogStrategy(string text)
        {
            _text = text;
        }

        public void Reset()
        {
            
        }
    }
}
