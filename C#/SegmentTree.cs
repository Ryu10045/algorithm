namespace MyAlgorithm.DataStruct;

public class SegmentTree
{
    private long[] data;
    private long Identity;
    private Func<long, long, long> Operater;
    public int leafCnt { get; }

    private static readonly Func<long, long, long> def = (a, b) =>
    {
        if (a >= b) return b;
        else return a;
    };

    /// <summary>
    /// セグメント木を生成。デフォルトでは区間最小値を求めるものになっている。
    /// </summary>
    /// <param name="ints">基となるデータ</param>
    /// <param name="identity">モノイドの単位元</param>
    /// <param name="op">比較子。デフォルトではより小さい方を返す関数になっている。</param>
    public SegmentTree(long[] ints, long identity = long.MaxValue, Func<long, long, long>? op = null)
    {
        op ??= def;
        this.Identity = identity;
        this.Operater = op;
        leafCnt = 1;
        while (leafCnt < ints.Length) leafCnt <<= 1;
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
            data[i] = this.Operater(data[2 * i + 1], data[2 * i + 2]);
        }
    }

    public void Updata(int ind, long val)
    {
        ind += leafCnt - 1;
        data[ind] = val;

        while (ind > 0)
        {
            ind = (ind - 1) / 2;
            data[ind] = this.Operater(data[2 * ind + 1], data[2 * ind + 2]);
        }
    }

    /// <summary>
    /// [l,r)において渡されたComparerに基づき値を求める
    /// 0-indexで引数は渡すこと
    /// </summary>
    /// <param name="l"></param>
    /// <param name="r"></param>
    /// <returns></returns>
    public long Query(int l, int r)
    {
        return Query(l, r, 0, 0, leafCnt);
    }

    //[l,r)を探索。今いるノードがk番目. [a,b)はkに対応する区間
    private long Query(int l, int r, int k, int a, int b)
    {
        if (r <= a || b <= l) return this.Identity;

        if (l <= a && b <= r) return this.data[k];

        int m = (a + b) / 2;
        long v1 = Query(l, r, 2 * k + 1, a, m);
        long v2 = Query(l, r, 2 * k + 2, m, b);

        return Operater(v1, v2);
    }
}
