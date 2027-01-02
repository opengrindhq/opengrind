class Solution {
    public int minIncrements(int n, int[] cost) {
        // Node i is cost[i - 1]; a 1-indexed copy keeps the children of node i at 2 * i and 2 * i + 1.
        long[] c = new long[n + 1];
        for (int i = 0; i < n; i++) {
            c[i + 1] = cost[i];
        }
        long total = 0;
        for (int i = n / 2; i >= 1; i--) {
            long left = c[2 * i], right = c[2 * i + 1];
            long gap = Math.abs(left - right);
            total += gap;
            c[i] += Math.max(left, right);
        }
        return (int) total;
    }
}
