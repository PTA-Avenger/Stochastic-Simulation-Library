namespace StochasticSim.Kinetics.Collections;

/// <summary>
/// A min-priority queue where entries can be efficiently updated by index.
/// Used for the Gibson-Bruck Next Reaction Method.
/// </summary>
internal sealed class IndexedPriorityQueue
{
    private readonly int[] _heap;      // Stores reaction indices
    private readonly int[] _pos;       // Stores position in heap for each reaction index
    private readonly double[] _values; // Stores firing times
    private int _size;

    public IndexedPriorityQueue(int capacity)
    {
        _heap = new int[capacity + 1];
        _pos = new int[capacity];
        Array.Fill(_pos, -1);
        _values = new double[capacity];
        _size = 0;
    }

    public void Insert(int index, double value)
    {
        _size++;
        _heap[_size] = index;
        _pos[index] = _size;
        _values[index] = value;
        Swim(_size);
    }

    public int Peek() => _heap[1];

    public double PeekValue() => _values[_heap[1]];

    public void Update(int index, double newValue)
    {
        _values[index] = newValue;
        Swim(_pos[index]);
        Sink(_pos[index]);
    }

    public void RemoveMin()
    {
        int min = _heap[1];
        Exchange(1, _size);
        _pos[min] = -1;
        _size--;
        Sink(1);
    }

    private void Swim(int k)
    {
        while (k > 1 && _values[_heap[k]] < _values[_heap[k / 2]])
        {
            Exchange(k, k / 2);
            k /= 2;
        }
    }

    private void Sink(int k)
    {
        while (2 * k <= _size)
        {
            int j = 2 * k;
            if (j < _size && _values[_heap[j + 1]] < _values[_heap[j]]) j++;
            if (_values[_heap[k]] <= _values[_heap[j]]) break;
            Exchange(k, j);
            k = j;
        }
    }

    private void Exchange(int i, int j)
    {
        int temp = _heap[i];
        _heap[i] = _heap[j];
        _heap[j] = temp;
        _pos[_heap[i]] = i;
        _pos[_heap[j]] = j;
    }
}
