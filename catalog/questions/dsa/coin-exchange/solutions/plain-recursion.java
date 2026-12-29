class Solution {
    public long maxCoinValue(long coin) {
        return best(coin);
    }

    private long best(long v) {
        if (v < 2) return v;  // a coin of 0 or 1 only exchanges for coins worth 0
        long exchanged = 0;
        for (int part = 2; part <= 4; part++) {
            exchanged += best(v / part);
        }
        long result = Math.max(v, exchanged);
        return result;
    }
}
