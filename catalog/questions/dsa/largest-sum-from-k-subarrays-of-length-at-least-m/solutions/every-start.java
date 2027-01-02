class Solution {
    public int maxSum(int[] nums, int k, int m) {
        int n = nums.length;
        long NEG = -(1L << 60);
        long[] pre = new long[n + 1];
        for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
        // total[j][i]: the best total of exactly j subarrays inside the first i elements.
        long[][] total = new long[k + 1][n + 1];
        for (int j = 1; j <= k; j++) {
            Arrays.fill(total[j], NEG);
            for (int i = j * m; i <= n; i++) {
                // The last subarray ends at element i and starts right after the first s elements.
                List<Long> tries = new ArrayList<>();
                for (int s = (j - 1) * m; s <= i - m; s++)
                    tries.add(total[j - 1][s] + pre[i] - pre[s]);
                long take = Collections.max(tries);
                long skip = total[j][i - 1];
                total[j][i] = Math.max(skip, take);
            }
        }
        return (int) total[k][n];
    }
}
