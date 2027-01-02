class Solution {
    public int maxSum(int[] nums, int k, int m) {
        int n = nums.length;
        long NEG = -(1L << 60);
        long[] pre = new long[n + 1];
        for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
        // Row i holds the best total of each count inside the first i elements. Only the last m + 1 rows are kept.
        int w = m + 1;
        long[][] rows = new long[w][k + 1];
        for (long[] row : rows) Arrays.fill(row, NEG);
        rows[0][0] = 0;
        // best[j]: what the best start so far is worth to the j-th subarray.
        long[] best = new long[k + 1];
        Arrays.fill(best, NEG);
        for (int i = 1; i <= n; i++) {
            int s = i - m;
            long[] row = rows[(i - 1) % w].clone();
            for (int j = 1; j <= Math.min(k, i / m); j++) {
                // Starting right after the first s elements has just become long enough.
                long before = rows[s % w][j - 1];
                long worth = before - pre[s];
                best[j] = Math.max(best[j], worth);
                long take = pre[i] + best[j];
                long skip = row[j];
                row[j] = Math.max(skip, take);
            }
            rows[i % w] = row;
        }
        return (int) rows[n % w][k];
    }
}
