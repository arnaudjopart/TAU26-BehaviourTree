namespace ai.behaviourTree
{
    public interface IStrategy
    {
        Node.Status Process(float deltaTime);
        void Reset();
    }
}