class Solution {
    public int maxProfit(int[] prices) {
        int holding = -prices[0];
        int sold = Integer.MIN_VALUE;
        int rest = 0;
        for (int i = 1; i < prices.length; i++) {
            int previousSold = sold;
            sold = holding + prices[i];
            int buy = rest - prices[i];
            holding = Math.max(holding, buy);
            rest = Math.max(rest, previousSold);
        }
        return Math.max(sold, rest);
    }
}
