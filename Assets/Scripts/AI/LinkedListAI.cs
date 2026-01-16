using System;

public class Node<T>
{
    public T Value;
    public Node<T> Next;

    public Node(T value)
    {
        Value = value;
        Next = null;
    }
}

public class LinkedListAI<T>
{
    public Node<T> Head { get; private set; }
    public Node<T> Tail { get; private set; }

    public void AddLast(T value)
    {
        Node<T> newNode = new Node<T>(value);
        if (Head == null)
        {
            Head = newNode;
            Tail = newNode;
        }
        else
        {
            Tail.Next = newNode;
            Tail = newNode;
        }
    }
    public int Count
    {
        get
        {
            int count = 0;
            Node<T> current = Head;
            while (current != null)
            {
                count++;
                current = current.Next;
            }
            return count;
        }
    }

    public void RemoveFirst()
    {
        if (Head == null)
        {
            return;
        }

        Head = Head.Next;

        if (Head == null)
        {
            Tail = null;
        }
    }
}