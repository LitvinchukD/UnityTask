
namespace UTask
{
    internal interface ILinkedNode<T> where T : class
    {
        T NextNode { get; set; }
    }
}
