class Solution {
    public long maxThirdSum(int[] nums) {
        int n = nums.length;
        long[] dp = new long[n + 1];
        Arrays.fill(dp, -1L);
        dp[0] = 0;
        for (int start = 0; start < n; start++) {
            if (dp[start] < 0) continue;
            int a = Integer.MAX_VALUE, b = Integer.MAX_VALUE, c = Integer.MAX_VALUE;
            for (int end = start + 1; end <= n; end++) {
                int v = nums[end - 1];
                if (v < a) { c = b; b = a; a = v; }
                else if (v < b) { c = b; b = v; }
                else if (v < c) { c = v; }
                if (end - start >= 3) dp[end] = Math.max(dp[end], dp[start] + c);
            }
        }
        return dp[n];
    }
}
