class Solution {
    public int minimumCoins(int[] prices) {
        int n = prices.length;
        // cost[f] is the fewest coins to own fruits f up to n, given that fruit f is bought. Past the end, cost is 0.
        int[] cost = new int[n + 2];
        for (int f = n; f >= 1; f--) {
            int price = prices[f - 1];
            int reach = Math.min(2 * f + 1, n + 1); // the next purchase comes no later than this; n + 1 means there is none
            int pick = f + 1;
            for (int other = f + 2; other <= reach; other++) {
                if (cost[other] < cost[pick]) {
                    pick = other;
                }
            }
            int total = price + cost[pick];
            cost[f] = total;
        }
        return cost[1];
    }
}
