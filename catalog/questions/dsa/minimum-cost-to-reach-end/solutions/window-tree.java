class Solution {
    public int minCost(int[] arr, int k) {
        int n = arr.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (x, y) -> arr[x] - arr[y]);
        int[] values = new int[n];
        int[] pos = new int[n];
        for (int p = 0; p < n; p++) {
            values[p] = arr[order[p]];
            pos[order[p]] = p;
        }
        int size = 1;
        while (size < n) size *= 2;
        long inf = (long) 1e15;
        long[] below = new long[2 * size];
        long[] above = new long[2 * size];
        Arrays.fill(below, inf);
        Arrays.fill(above, inf);
        long[] dp = new long[n];
        for (int j = 1; j < n; j++) {
            int i = j - 1;
            int height = arr[i];
            update(below, size, pos[i], dp[i] - height);
            update(above, size, pos[i], dp[i] + height);
            if (j - 1 - k >= 0) {
                int old = j - 1 - k;
                update(below, size, pos[old], inf);
                update(above, size, pos[old], inf);
            }
            int hi = upperBound(values, arr[j]);
            int lo = lowerBound(values, arr[j]);
            long under = query(below, size, 0, hi);
            long over = query(above, size, lo, n);
            long up = under + arr[j];
            long down = over - arr[j];
            dp[j] = Math.min(up, down);
        }
        return (int) dp[n - 1];
    }

    private static void update(long[] tree, int size, int p, long v) {
        p += size;
        tree[p] = v;
        for (p /= 2; p >= 1; p /= 2) tree[p] = Math.min(tree[2 * p], tree[2 * p + 1]);
    }

    private static long query(long[] tree, int size, int l, int r) {
        long res = (long) 1e15;
        l += size;
        r += size;
        while (l < r) {
            if ((l & 1) == 1) res = Math.min(res, tree[l++]);
            if ((r & 1) == 1) res = Math.min(res, tree[--r]);
            l >>= 1;
            r >>= 1;
        }
        return res;
    }

    private static int lowerBound(int[] v, int x) {
        int lo = 0, hi = v.length;
        while (lo < hi) {
            int m = (lo + hi) >>> 1;
            if (v[m] < x) lo = m + 1; else hi = m;
        }
        return lo;
    }

    private static int upperBound(int[] v, int x) {
        int lo = 0, hi = v.length;
        while (lo < hi) {
            int m = (lo + hi) >>> 1;
            if (v[m] <= x) lo = m + 1; else hi = m;
        }
        return lo;
    }
}
