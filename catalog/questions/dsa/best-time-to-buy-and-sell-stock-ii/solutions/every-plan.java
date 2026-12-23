class Solution {
    public int maxProfit(int[] prices) {
        int total = best(prices, 0, false);
        return total;
    }

    // The most money the days from `day` on can add, given whether we hold a share.
    private int best(int[] prices, int day, boolean holding) {
        if (day == prices.length) return 0; // an unsold share is worth nothing now
        int price = prices[day];
        String move = "wait";
        int waited = best(prices, day + 1, holding);
        int after, moved;
        if (holding) {
            move = "sell";
            after = best(prices, day + 1, false);
            moved = after + price;
        } else {
            move = "buy";
            after = best(prices, day + 1, true);
            moved = after - price;
        }
        int answer = Math.max(waited, moved);
        return answer;
    }
}
