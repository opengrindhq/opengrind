class Solution {
    public int buyChoco(int[] prices, int money) {
        int best = -1;  // -1: no pair fits yet
        for (int i = 0; i < prices.length; i++) {
            for (int j = i + 1; j < prices.length; j++) {
                int cost = prices[i] + prices[j];
                if (cost <= money && (best == -1 || cost < best)) {
                    best = cost;
                }
            }
        }
        return best != -1 ? money - best : money;
    }
}
