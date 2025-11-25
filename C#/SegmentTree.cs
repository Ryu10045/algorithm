namespace MyAlgorithm;

public class DataStruct
{
    public class SegmentTree
    {
        private long[] data;
        public int leafCnt { get; }

        public SegmentTree(long[] ints, long identity)
        {
            leafCnt = 1;
            while (leafCnt <= ints.Length) leafCnt <<= 1;
            data = new long[2 * leafCnt - 1];
            for (int i = 0; i < data.Length; i++) data[i] = identity;

            //葉にデータを格納
            for (int i = 0; i < ints.Length; i++)
            {
                data[leafCnt + i - 1] = ints[i];
            }

            //親へと辿って値を更新していく
            for (int i = leafCnt - 2; i >= 0; i--)
            {
                if (data[2 * i + 1] <= data[2 * i + 2]) data[i] = data[2 * i + 1];
                else data[i] = data[2 * i + 2];
            }
        }

        public void Updata(int ind, long val)
        {
            ind += leafCnt - 1;
            data[ind] = val;

            while (ind > 0)
            {
                ind = (ind - 1) / 2;
                if (data[2 * ind + 1] <= data[2 * ind + 2]) data[ind] = data[2 * ind + 1];
                else data[ind] = data[2 * ind + 2];
            }
        }

        public long top() { return data[0]; }
    }
}