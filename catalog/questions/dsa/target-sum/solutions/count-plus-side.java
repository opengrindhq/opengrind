class Solution {
    public int findTargetSumWays(int[] nums, int target) {
        int total = 0;
        for (int x : nums) total += x;
        if (Math.abs(target) > total || (total + target) % 2 != 0) return 0;
        int goal = (total + target) / 2;
        int[] ways = new int[goal + 1];
        ways[0] = 1;
        for (int x : nums) {
            // Going down, ways[rest] has not counted this x yet, so x is used at most once.
            for (int s = goal; s >= x; s--) {
                int rest = s - x;
                int skip = ways[s];     // x goes on the minus side
                int take = ways[rest];  // x goes on the plus side
                ways[s] = skip + take;
            }
        }
        return ways[goal];
    }
}
