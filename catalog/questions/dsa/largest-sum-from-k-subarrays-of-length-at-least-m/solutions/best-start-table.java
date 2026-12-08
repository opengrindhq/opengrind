class Solution {
    public int maxSum(int[] nums, int k, int m) {
        int n = nums.length;
        long NEG = -(1L << 60);
        long[] pre = new long[n + 1];
        for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
        int w = m + 1;
        long[][] rows = new long[w][k + 1];
        for (long[] row : rows) Arrays.fill(row, NEG);
        rows[0][0] = 0;
        long[] best = new long[k + 1];
        Arrays.fill(best, NEG);
        for (int i = 1; i <= n; i++) {
            int s = i - m;
            if (s >= 0) {
                for (int j = 1; j <= Math.min(k, s / m + 1); j++)
                    best[j] = Math.max(best[j], rows[s % w][j - 1] - pre[s]);
            }
            long[] row = rows[(i - 1) % w].clone();
            for (int j = 1; j <= Math.min(k, i / m); j++)
                row[j] = Math.max(row[j], pre[i] + best[j]);
            rows[i % w] = row;
        }
        return (int) rows[n % w][k];
    }
}
