using MyAlgorithm;

class Program
{
    static void Main(string[] args)
    {
        long[] ints = { 3, 2, 5, 6, 1, 7, 9 };
        var sg = new DataStruct.SegmentTree(ints, long.MaxValue);
        Console.WriteLine(sg.top());
        sg.Updata(4, 2);
        Console.WriteLine(sg.top());
    }
}
