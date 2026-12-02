using System;
using UnityEngine;

namespace ai.behaviourTree
{
    public class BehaviourTest : MonoBehaviour
    {
        private BehaviourTree _behaviourTree;

        private void Start()
        {
            _behaviourTree = new BehaviourTree("Test");
            var sequence = new Sequence("Test");
            sequence.AddNode(new Leaf("Test", new ActionStrategy(() => Debug.Log("Test-01"))));
            sequence.AddNode(new Leaf("Wait For One Second", new WaitForSeconds(1)));
            sequence.AddNode(new Leaf("Test", new ActionStrategy(() => Debug.Log("Test-02"))));
            _behaviourTree.AddChild(sequence);
            //_behaviourTree.PrintTree();
        }

        private void Update()
        {
            _behaviourTree.Run(Time.deltaTime);
        }
    }
    public class WaitForSeconds : IStrategy
    {
        private readonly float _duration;
        private float _timer;

        public WaitForSeconds(float seconds)
        {
            _duration =  seconds;
            _timer = 0;
        }
        public Node.Status Process(float deltaTime)
        {
            _timer+=deltaTime;
            if(_timer < _duration) return Node.Status.Running;
            Reset();
            return Node.Status.Success;
            
        }

        public void Reset()
        {
            _timer = 0;
        }
    }
}