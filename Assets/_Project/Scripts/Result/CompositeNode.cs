using System.Collections.Generic;

namespace ai.behaviourTree
{
    public abstract class CompositeNode : Node
    {
        protected List<Node> _children;
        protected int _childIndex;
        
        protected CompositeNode(string name) : base(name)
        {
            
        }
        public void AddNode(Node node)
        {
            _children.Add(node);
        }

        public override void Reset()
        {
            _childIndex = 0;
            foreach (Node child in _children) child.Reset();
        }
        public override IEnumerable<Node> children => _children;
    }
}