class Solution {
    public int minMoves(int[] nums, int limit) {
        int n = nums.length, pairs = n / 2;
        // gain[t]: change in how many pairs can reach total t with one move; exact[t]: pairs already at t.
        int[] gain = new int[2 * limit + 2];
        int[] exact = new int[2 * limit + 2];
        for (int i = 0; i < pairs; i++) {
            int a = nums[i], b = nums[n - 1 - i];
            gain[Math.min(a, b) + 1]++;
            gain[Math.max(a, b) + limit + 1]--;
            exact[a + b]++;
        }
        int best = 2 * pairs, reachable = 0;
        for (int total = 2; total <= 2 * limit; total++) {
            reachable += gain[total];
            best = Math.min(best, 2 * pairs - reachable - exact[total]);
        }
        return best;
    }
}
