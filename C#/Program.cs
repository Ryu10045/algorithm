using MyAlgorithm;
using MyAlgorithm.DataStruct;

class Program
{
    static void Main(string[] args)
    {
        long[] ints = { 3, 2, 5, 6, 1, 7, 9 };
        var sg = new SegmentTree(ints, long.MaxValue);
        Console.WriteLine(sg.Query(0, 7));
    }
}
