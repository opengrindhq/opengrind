class Solution {
    // Stands in for "no such choice"; far below any real sum, and clamped so it never overflows.
    private static final long NEG = -1000000000000000L;

    // The best sums for each node's stretch, by which of its two ends are picked.
    private long[] none, last, first, both;

    public int bestPicksSumAfterUpdates(int[] nums, int[][] queries) {
        final long MOD = 1000000007L;
        int n = nums.length;
        int size = 1;
        while (size < n) size *= 2;
        // The children of a node are at 2 * node and 2 * node + 1; the leaves start at size.
        none = new long[2 * size];
        last = new long[2 * size];
        first = new long[2 * size];
        both = new long[2 * size];
        // Padding leaves hold 0, which never changes the best sum.
        for (int i = 0; i < size; i++) setLeaf(size + i, i < n ? nums[i] : 0);
        for (int node = size - 1; node >= 1; node--) merge(node);

        long total = 0;
        for (int[] q : queries) {
            int node = size + q[0];
            setLeaf(node, q[1]);
            while (node > 1) {
                node /= 2;
                merge(node);
            }
            long best = Math.max(Math.max(none[1], last[1]), Math.max(first[1], both[1]));
            total = (total + best) % MOD;
        }
        return (int) total;
    }

    private void setLeaf(int node, long value) {
        none[node] = 0;
        last[node] = NEG;
        first[node] = NEG;
        both[node] = value;
    }

    // At the cut, left's last and right's first may not both be picked.
    private void merge(int node) {
        int left = 2 * node, right = 2 * node + 1;
        none[node] = max(none[left] + none[right], none[left] + first[right], last[left] + none[right]);
        last[node] = max(none[left] + last[right], none[left] + both[right], last[left] + last[right]);
        first[node] = max(first[left] + none[right], first[left] + first[right], both[left] + none[right]);
        both[node] = max(first[left] + last[right], first[left] + both[right], both[left] + last[right]);
    }

    private static long max(long x, long y, long z) {
        return Math.max(NEG, Math.max(x, Math.max(y, z)));
    }
}
