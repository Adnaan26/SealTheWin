using System;

//Queue array system
public class QueueArray<T> : IQueue<T>{

    private const int DefaultCapacity = 10;
    private int front = 0;
    private int back = 0;
    private int size = 0;

    private T[] items = new T[DefaultCapacity];

    public void Enqueue(T item)
    {
        items[back] = item;
        size++;
        back++;

        if(back >= items.Length)
        
            back = 0;
            
        if(back == front)

            IncreaseCapacity();
        
    }

    public T Dequeue()
    {
        if(IsEmpty()){
            throw new InvalidOperationException("Can't dequeue on an empty queue.");
        }

        T value = items[front];
       
        front ++; 
        size--;

        if(front >= items.Length)
            front = 0;

        return value;
    }
    
    public bool IsEmpty()
    {
        return size == 0;
    }

    private void IncreaseCapacity(){
        T[] newItems = new T[items.Length * 2];

        int index = 0;
       while(!IsEmpty()){
        newItems[index] = Dequeue();
        index++;
       }
       
        front = 0;
        back = size = items.Length;
        items = newItems;
    }
}