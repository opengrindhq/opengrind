class Solution {
    public int rob(int[] nums) {
        int n = nums.length;
        // best[k]: the most coins from the first k shops. No shops, no coins.
        int[] best = new int[n + 1];
        for (int k = 1; k <= n; k++) {
            int money = nums[k - 1];
            int skip = best[k - 1];
            int rest = k > 1 ? best[k - 2] : 0;  // robbing this shop rules out the one before
            int take = rest + money;
            best[k] = Math.max(take, skip);
        }
        return best[n];
    }
}
