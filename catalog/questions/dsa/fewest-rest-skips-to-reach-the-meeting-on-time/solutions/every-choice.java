class Solution {
    private static final int UNREACHABLE = 1_000_000_000;

    public int minSkips(int[] dist, int speed, int hoursBefore) {
        // The clock is kept in units of 1/speed hour, so every reading is a whole number.
        long limit = (long) hoursBefore * speed;
        int result = fewest(dist, speed, limit, 0, 0);
        return result >= UNREACHABLE ? -1 : result;
    }

    // Fewest rests to skip from road i onwards, when the clock shows `clock` as road i starts.
    private int fewest(int[] dist, int speed, long limit, int i, long clock) {
        long arrive = clock + dist[i];
        if (i == dist.length - 1) {
            return arrive <= limit ? 0 : UNREACHABLE;
        }
        int best = UNREACHABLE;
        for (int skip = 0; skip < 2; skip++) {
            // Rest until the next whole hour, or skip the rest and leave straight away.
            long leave = skip == 1 ? arrive : (arrive + speed - 1) / speed * speed;
            best = Math.min(best, skip + fewest(dist, speed, limit, i + 1, leave));
        }
        return best;
    }
}
