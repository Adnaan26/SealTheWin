using System;
using System.Collections.Generic;
using UnityEngine;

public class ChainedHashTable<TKey, TValue> : MonoBehaviour where TKey : IComparable<TKey>
{
     // Array of lists (buckets), where each bucket stores key-value pairs that hash to the same index
    private List<Pair<TKey, TValue>>[] buckets;
    
    // Size of the hash table 
    private const int InitialCapacity = 20;
    
    // This will resize the table 
    private float loadFactor = 0.75f;
    
    // This is the amount of elements that will be captured
    public int Size { get; private set; }

    public TValue this[TKey key]
    {
        get { return Find(key); }
        set { Set(key, value); }
    }

    // constructor to initialise the table 
    public ChainedHashTable()
    {
        Clear();
    }

    // Method to clear the table and reset all the buckets 
    public void Clear()
    {
        buckets = new List<Pair<TKey, TValue>>[InitialCapacity];

        // Initialize each bucket as an empty list
        for (int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<Pair<TKey, TValue>>();
        }
        Size = 0;
    }

    // This will add a new Key value 
    public void Add(TKey key, TValue value)
    {
        int index = Hash(key); // Get bucket index using hash function
        var bucket = buckets[index]; // Get the list at that index (bucket)

        foreach (var pair in bucket)
        {
            if (pair.Key.CompareTo(key) == 0)
                throw new ArgumentException("Key already exists.");
        }

         // Add new pair to the end of the bucket list
        bucket.Add(new Pair<TKey, TValue>(key, value));
        Size++;

        if ((float)Size / buckets.Length > loadFactor)
        {
            IncreaseCapacity();
        }
    }

    // This will return the key value 
    public TValue Find(TKey key)
    {
        int index = Hash(key);
        var bucket = buckets[index];

        foreach (var pair in bucket)
        {
            if (pair.Key.CompareTo(key) == 0)
                return pair.Value;
        }

        throw new KeyNotFoundException("Key does not exist.");
    }

    public void Set(TKey key, TValue value)
    {
        int index = Hash(key);
        var bucket = buckets[index];

        for (int i = 0; i < bucket.Count; i++)
        {
            if (bucket[i].Key.CompareTo(key) == 0)
            {
                bucket[i].Value = value;
                return;
            }
        }

        throw new KeyNotFoundException("Key does not exist.");
    }

    // Removes key value and returns the value 
    public TValue FindAndRemove(TKey key)
    {
        int index = Hash(key);
        var bucket = buckets[index];

        for (int i = 0; i < bucket.Count; i++)
        {
            if (bucket[i].Key.CompareTo(key) == 0)
            {
                TValue value = bucket[i].Value;
                bucket.RemoveAt(i);
                Size--;
                return value;
            }
        }

        throw new KeyNotFoundException("Key does not exist.");
    }

    // Check for key
    public bool ContainsKey(TKey key)
    {
        int index = Hash(key);
        var bucket = buckets[index];

        foreach (var pair in bucket)
        {
            if (pair.Key.CompareTo(key) == 0)
                return true;
        }

        return false;
    }

    // Doubles buckets size 
    private void IncreaseCapacity()
    {
        var oldBuckets = buckets;
        buckets = new List<Pair<TKey, TValue>>[oldBuckets.Length * 2];
        for (int i = 0; i < buckets.Length; i++)
        {
            buckets[i] = new List<Pair<TKey, TValue>>();
        }

        // Adds new pairs into array
        Size = 0;
        foreach (var bucket in oldBuckets)
        {
            foreach (var pair in bucket)
            {
                Add(pair.Key, pair.Value);
            }
        }
    }

    private int Hash(TKey key)
    {
        return Math.Abs(key.GetHashCode() % buckets.Length);
    }

    private class Pair<XKey, XValue>
    {
        public XKey Key;
        public XValue Value;

        public Pair(XKey key, XValue value)
        {
            Key = key;
            Value = value;
        }
    }
}