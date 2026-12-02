using System.Collections.Generic;
using UnityEngine;

namespace ai.behaviourTree
{
    public abstract class Node
    {
        public enum Status
        {
            Running,
            Success,
            Failure
        }
        public readonly string name;

        protected Node(string name = "Node")
        {
            this.name = name;
        }

        public virtual IEnumerable<Node> children => new List<Node>();

        public abstract Status Run(float deltaTime);
        public abstract void Reset();
        
        
    }
}
