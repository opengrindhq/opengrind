class ProgressionArray {
    private final int n;
    private final long[] prefix;
    private final long[] constantSum;
    private final long[] constantAway;
    private final long[] positionSum;
    private final long[] positionAway;

    public ProgressionArray(int[] arr) {
        n = arr.length;
        prefix = new long[n + 1];
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + arr[i];
        }
        constantSum = new long[n + 2];
        constantAway = new long[n + 2];
        positionSum = new long[n + 2];
        positionAway = new long[n + 2];
    }

    public void update(int l, int r, int val) {
        long a = (long) val - l;
        point(l, a, 1);
        point(r + 1, -a, -1);
    }

    public long rangeSum(int l, int r) {
        long upToR = prefixTotal(r);
        long beforeL = prefixTotal(l - 1);
        return upToR - beforeL;
    }

    private void point(int j, long da, long db) {
        add(constantSum, j, da);
        add(constantAway, j, j * da);
        add(positionSum, j, db);
        add(positionAway, j, (long) j * (j - 1) / 2 * db);
    }

    private long prefixTotal(int x) {
        // Count every change from position 0, then take away the positions before it.
        long cells = x + 1;
        long t = (long) x * (x + 1) / 2;
        long cSum = query(constantSum, x);
        long cAway = query(constantAway, x);
        long pSum = query(positionSum, x);
        long pAway = query(positionAway, x);
        long constantPart = cells * cSum - cAway;
        long positionPart = t * pSum - pAway;
        long total = prefix[x] + constantPart + positionPart;
        return total;
    }

    // Each of the four is a Fenwick tree over the positions where changes were made.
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
