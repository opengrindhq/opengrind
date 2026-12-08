class Solution {
    // Stands in for "no such choice"; far below any real sum, and clamped so it never overflows.
    private static final long NEG = -1000000000000000L;

    public int bestPicksSumAfterUpdates(int[] nums, int[][] queries) {
        final long MOD = 1000000007L;
        int n = nums.length;
        int size = 1;
        while (size < n) size *= 2;
        // Per node: a, b, c, d are the best sums for (first picked?, last picked?) = (0,0), (0,1), (1,0), (1,1).
        long[] a = new long[2 * size];
        long[] b = new long[2 * size];
        long[] c = new long[2 * size];
        long[] d = new long[2 * size];
        // Padding leaves hold 0, which never changes the best sum.
        for (int i = 0; i < size; i++) {
            setLeaf(a, b, c, d, size + i, i < n ? nums[i] : 0);
        }
        for (int node = size - 1; node >= 1; node--) {
            pull(a, b, c, d, node);
        }

        long total = 0;
        for (int[] q : queries) {
            int node = size + q[0];
            setLeaf(a, b, c, d, node, q[1]);
            for (node /= 2; node >= 1; node /= 2) {
                pull(a, b, c, d, node);
            }
            long best = Math.max(Math.max(a[1], b[1]), Math.max(c[1], d[1]));
            total = (total + best) % MOD;
        }
        return (int) total;
    }

    private static void setLeaf(long[] a, long[] b, long[] c, long[] d, int node, long value) {
        a[node] = 0;
        b[node] = NEG;
        c[node] = NEG;
        d[node] = value;
    }

    // The two ends meeting at the seam may not both be picked.
    private static void pull(long[] a, long[] b, long[] c, long[] d, int node) {
        int L = 2 * node, R = 2 * node + 1;
        a[node] = Math.max(NEG, Math.max(a[L] + a[R], Math.max(a[L] + c[R], b[L] + a[R])));
        b[node] = Math.max(NEG, Math.max(a[L] + b[R], Math.max(a[L] + d[R], b[L] + b[R])));
        c[node] = Math.max(NEG, Math.max(c[L] + a[R], Math.max(c[L] + c[R], d[L] + a[R])));
        d[node] = Math.max(NEG, Math.max(c[L] + b[R], Math.max(c[L] + d[R], d[L] + b[R])));
    }
}
