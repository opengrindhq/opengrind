class Solution {
    public int maxStocks(int[] prices, int amount) {
        int n = prices.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(prices[a], prices[b]));
        long budget = amount, total = 0;
        for (int d : order) {
            long limit = d + 1;
            long buy = Math.min(limit, budget / prices[d]);
            total += buy;
            budget -= buy * prices[d];
        }
        return (int) total;
    }
}
