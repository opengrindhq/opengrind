class Solution {
    public int waysToSplit(int[] nums) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        long total = prefix[n];
        long ways = 0;
        for (int a = 1; a < n - 1; a++) {
            for (int b = a + 1; b < n; b++) {
                long left = prefix[a];
                long mid = prefix[b] - prefix[a];
                long right = total - prefix[b];
                if (left <= mid && mid <= right) {
                    ways++;
                }
            }
        }
        return (int) (ways % MOD);
    }
}
