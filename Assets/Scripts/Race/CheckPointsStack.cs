using System;

//Stacks system

public class CheckPointsStack<T>
{
    private class Node
    {
        public T Value;
        public Node Next;

        public Node(T value, Node next)
        {
            Value = value;
            Next = next;
        }
    }

    private Node top;
    private int count;

    public int Count => count;

    public void Push(T item)
    {
        top = new Node(item, top);
        count++;
    }

    public T Pop()
    {
        if (top == null)
        {
            throw new InvalidOperationException("Stack is empty.");
        }

        T value = top.Value;
        top = top.Next;
        count--;
        return value;
    }

    public T Peek()
    {
        if (top == null)
        {
            throw new InvalidOperationException("Stack is empty.");
        }
        return top.Value;
    }
}