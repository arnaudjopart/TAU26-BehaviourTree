using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace ai.behaviourTree
{
    public class BehaviourTree : Node
    {
        Node _root;
        public override Status Run(float deltaTime)
        {
            return _root.Run(deltaTime);
        }

        public override void Reset()
        {
            
        }

        public BehaviourTree(string name) : base(name)
        {
            
        }

        public void AddChild(Node child)
        {
            _root = child;
        }

        public override IEnumerable<Node> children => new List<Node>{_root};

        public void PrintTree() {
            StringBuilder sb = new StringBuilder();
            PrintNode(this, 0, sb);
            Debug.Log(sb.ToString());
        }

        static void PrintNode(Node node, int indentLevel, StringBuilder sb) {
            sb.Append(' ', indentLevel * 2).AppendLine(node.name);
            foreach (Node child in node.children) {
                PrintNode(child, indentLevel + 1, sb);
            }
        }
    }
}