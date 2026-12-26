class Solution {
    public int minOrangeCost(int[] cost, int w) {
        int result = cheapestFor(cost, w);
        return result;
    }

    // The lowest price for exactly `left` kg, or -1 if it can't be bought.
    private int cheapestFor(int[] cost, int left) {
        if (left == 0) return 0;
        int best = -1;
        for (int i = 0; i < cost.length; i++) {
            int price = cost[i];
            int size = i + 1;
            if (price == -1 || size > left) continue;
            int rest = left - size;  // the kg still to buy after this packet
            int restPrice = cheapestFor(cost, rest);
            if (restPrice == -1) continue;
            int total = restPrice + price;
            if (best == -1 || total < best) best = total;
        }
        return best;
    }
}
