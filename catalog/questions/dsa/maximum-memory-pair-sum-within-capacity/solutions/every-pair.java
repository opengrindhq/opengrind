class Solution {
    public long countBestSelections(long[] downloads, long[] games, long capacity) {
        // Brute force: try every item alone, then every download with every game.
        long best = 0;
        for (long x : downloads) if (x <= capacity) best = Math.max(best, x);
        for (long y : games) if (y <= capacity) best = Math.max(best, y);
        for (long x : downloads) {
            for (long y : games) {
                long total = x + y;
                if (total <= capacity) best = Math.max(best, total);
            }
        }
        long count = 0;
        for (long x : downloads) if (x == best) count++;
        for (long y : games) if (y == best) count++;
        for (long x : downloads) {
            for (long y : games) {
                if (x + y == best) count++;
            }
        }
        return count;
    }
}
