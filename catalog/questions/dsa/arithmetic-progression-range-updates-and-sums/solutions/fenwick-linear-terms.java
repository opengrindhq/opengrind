class ProgressionArray {
    private final int n;
    private final long[] prefix;
    private final long[] sa;
    private final long[] sb;
    private final long[] sc;
    private final long[] sd;

    public ProgressionArray(int[] arr) {
        n = arr.length;
        prefix = new long[n + 1];
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + arr[i];
        }
        sa = new long[n + 2];
        sb = new long[n + 2];
        sc = new long[n + 2];
        sd = new long[n + 2];
    }

    public void update(int l, int r, int val) {
        long a = (long) val - l;
        point(l, a, 1);
        point(r + 1, -a, -1);
    }

    public long rangeSum(int l, int r) {
        return prefixTotal(r) - prefixTotal(l - 1);
    }

    private void point(int j, long da, long db) {
        add(sa, j, da);
        add(sb, j, j * da);
        add(sc, j, db);
        add(sd, j, (long) j * (j - 1) / 2 * db);
    }

    private long prefixTotal(int x) {
        long t = (long) x * (x + 1) / 2;
        return prefix[x] + (x + 1) * query(sa, x) - query(sb, x) + t * query(sc, x) - query(sd, x);
    }

    private static void add(long[] tree, int i, long v) {
        for (; i < tree.length; i += i & -i) {
            tree[i] += v;
        }
    }

    private static long query(long[] tree, int i) {
        long s = 0;
        for (; i > 0; i -= i & -i) {
            s += tree[i];
        }
        return s;
    }
}
