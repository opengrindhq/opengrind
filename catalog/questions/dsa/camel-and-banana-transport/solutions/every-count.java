class Solution {
    public int maxBananas(int bananas, int capacity, int distance) {
        int best = 0;
        while (best < bananas) {
            int count = best + 1;
            long need = bananasNeeded(count, bananas, capacity, distance);
            if (need > bananas) {
                break;
            }
            best = count;
        }
        return best;
    }

    // Bananas needed at the start so that count arrive, or the first need above the stock.
    private long bananasNeeded(int count, int bananas, int capacity, int distance) {
        long need = count;
        for (int step = 0; step < distance; step++) {
            // A trip that comes back drops capacity - 2, and the last drops capacity - 1. Round up.
            long trips = Math.max(1, (need - 1 + capacity - 3) / (capacity - 2));
            long eaten = 2 * trips - 1; // trips forward and trips - 1 back, one banana each
            need += eaten;
            if (need > bananas) {
                break;
            }
        }
        return need;
    }
}
