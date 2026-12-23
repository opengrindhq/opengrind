class Solution {
    public int minFrogCost(int[] heights, int k) {
        int n = heights.length;
        // cost[i] is the least total cost to reach stair i.
        int[] cost = new int[n];
        for (int i = 1; i < n; i++) {
            int best = Integer.MAX_VALUE;
            // The last jump onto stair i came from one of the up to k stairs before it.
            for (int j = Math.max(0, i - k); j < i; j++) {
                int jump = Math.abs(heights[i] - heights[j]);
                int total = cost[j] + jump;
                best = Math.min(best, total);
            }
            cost[i] = best;
        }
        return cost[n - 1];
    }
}
