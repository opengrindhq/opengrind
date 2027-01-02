class Solution {
    public long maxThirdSum(int[] nums) {
        int n = nums.length;
        // dp[i] is the highest total for the first i values; -1 means no split yet
        long[] dp = new long[n + 1];
        Arrays.fill(dp, -1L);
        dp[0] = 0;
        for (int start = 0; start < n; start++) {
            if (dp[start] < 0) continue;
            // three smallest in the piece
            int first = Integer.MAX_VALUE, second = Integer.MAX_VALUE, third = Integer.MAX_VALUE;
            for (int end = start + 1; end <= n; end++) {
                int value = nums[end - 1];
                if (value < first) { third = second; second = first; first = value; }
                else if (value < second) { third = second; second = value; }
                else if (value < third) { third = value; }
                if (end - start >= 3) {
                    long offer = dp[start] + third;
                    dp[end] = Math.max(dp[end], offer);
                }
            }
        }
        return dp[n];
    }
}
