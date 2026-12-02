using System;
using UnityEngine;

namespace exo.behaviourTree
{
    public class BehaviourTreeTest : MonoBehaviour
    {
        private BehaviourTree _behaviourTree;
        private Sequence _testSequence;
        [SerializeField] private GameObject _lights;

        void Start()
        {
            _testSequence = new Sequence("DebugSequence");
            _testSequence.AddChild(new Leaf("Check", new Condition("Check", () => Time.timeSinceLevelLoad>5)));
            _testSequence.AddChild(new Leaf("First Debug", new DebugLogStrategy("DebugLog")));
            _testSequence.AddChild(
                new Leaf("Deactivate Light", new ActionStrategy("Lights", () =>
                {
                    _lights.SetActive(!_lights.activeSelf);
                } )));
            _testSequence.AddChild(new Leaf("Wait For 2 Seconds", new WaitForSecondsStrategy("Timer", 2f)));
            _testSequence.AddChild(new Leaf("Second Debug", new DebugLogStrategy(" Another DebugLog")));
            _testSequence.AddChild(new Leaf("Wait For 2 Seconds", new WaitForSecondsStrategy("Timer", 2f)));
        }

        private void Update()
        {
            _testSequence.Process(Time.deltaTime);
        }
    }

    public class WaitForSecondsStrategy : IStrategy
    {
        private readonly string _name;
        private readonly float _duration;
        private float _timer;

        public WaitForSecondsStrategy(string timer, float f)
        {
            _name =  timer;
            _duration = f;
        }

        public Node.State Process(float deltaTime)
        {
            _timer += deltaTime;
            return _timer >= _duration ? Node.State.Success : Node.State.Running;
        }

        public void Reset()
        {
            _timer = 0;
        }
    }

    public class Condition : IStrategy
    {
        private readonly string _name;
        private readonly Func<bool>  _predicate;

        public Condition(string name, Func<bool> predicate)
        {
            _name =  name;
            _predicate = predicate;
        }
        public Node.State Process(float deltaTime)
        {
            return _predicate()? Node.State.Success:Node.State.Failure;
        }

        public void Reset()
        {
            
        }
    }

    public class ActionStrategy : IStrategy
    {
        private readonly string _name;
        private Action _action;

        public ActionStrategy(string name, Action action)
        {
            _name =  name;
            _action =  action;
        }
        

        public Node.State Process(float deltaTime)
        {
            _action();
            return Node.State.Success;
        }
        
        public void Reset()
        {
        }
    }
}