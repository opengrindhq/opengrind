class Solution {
    public int minCostClimbingStairs(int[] cost) {
        int belowTwo = 0, belowOne = 0;
        for (int i = 2; i <= cost.length; i++) {
            // The cheapest total to reach step i comes from the step below it or the one below that.
            int next = Math.min(belowOne + cost[i - 1], belowTwo + cost[i - 2]);
            belowTwo = belowOne;
            belowOne = next;
        }
        return belowOne;
    }
}
