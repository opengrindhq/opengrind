class Solution {
    public int minCoverSum(int[] nums) {
        int n = nums.length;
        int chosen = nums[0] + path(nums, 1, n - 1, false, false);
        int skipped = path(nums, 1, n - 1, true, true);
        return Math.min(chosen, skipped);
    }

    // Cheapest cover of nums[from..to] as a straight line, with optional forced ends.
    private int path(int[] nums, int from, int to, boolean firstForced, boolean lastForced) {
        final int INF = 1000000000;
        int c = nums[from];
        int u = firstForced ? INF : 0;
        for (int i = from + 1; i <= to; i++) {
            int nc = Math.min(c, u) + nums[i];
            u = c;
            c = nc;
        }
        return lastForced ? c : Math.min(c, u);
    }
}
