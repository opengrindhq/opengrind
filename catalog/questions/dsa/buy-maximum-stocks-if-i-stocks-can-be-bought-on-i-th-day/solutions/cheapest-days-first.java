class Solution {
    public int maxStocks(int[] prices, int amount) {
        int n = prices.length;
        Integer[] days = new Integer[n];
        for (int i = 0; i < n; i++) {
            days[i] = i + 1;
        }
        Arrays.sort(days, (a, b) -> Integer.compare(prices[a - 1], prices[b - 1]));
        int left = amount, total = 0;
        for (int day : days) {
            int price = prices[day - 1];
            int affordable = left / price;
            int buy = Math.min(day, affordable);
            int cost = buy * price;
            total += buy;
            left -= cost;
        }
        return total;
    }
}
