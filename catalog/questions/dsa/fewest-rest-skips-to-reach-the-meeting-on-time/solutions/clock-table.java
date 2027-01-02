class Solution {
    public int minSkips(int[] dist, int speed, int hoursBefore) {
        int n = dist.length;
        // The clock is kept in units of 1/speed hour, so every reading is a whole number.
        long unreachable = Long.MAX_VALUE / 4;
        long limit = (long) hoursBefore * speed;
        long[] best = new long[n + 1];
        Arrays.fill(best, unreachable);
        best[0] = 0;
        for (int i = 0; i < n; i++) {
            boolean isLast = i == n - 1;
            long[] before = best;
            best = new long[n + 1];
            Arrays.fill(best, unreachable);
            for (int j = 0; j <= i; j++) {
                if (before[j] == unreachable) continue;
                long arrive = before[j] + dist[i];
                long rested = isLast ? arrive : (arrive + speed - 1) / speed * speed;
                best[j] = Math.min(best[j], rested);
                best[j + 1] = Math.min(best[j + 1], arrive);
            }
        }
        for (int skips = 0; skips <= n; skips++) {
            if (best[skips] <= limit) return skips;
        }
        return -1;
    }
}
