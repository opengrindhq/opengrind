class Solution {
    public int maxStocks(int[] prices, int amount) {
        List<Integer> unused = new ArrayList<>();
        for (int d = 1; d <= prices.length; d++) {
            unused.add(d);
        }
        int left = amount, total = 0;
        while (!unused.isEmpty()) {
            int at = 0;
            for (int k = 1; k < unused.size(); k++) {
                if (prices[unused.get(k) - 1] < prices[unused.get(at) - 1]) {
                    at = k;
                }
            }
            int day = unused.get(at);
            int price = prices[day - 1];
            if (price > left) {
                break;
            }
            unused.remove(at);
            int affordable = left / price;
            int buy = Math.min(day, affordable);
            int cost = buy * price;
            total += buy;
            left -= cost;
        }
        return total;
    }
}
