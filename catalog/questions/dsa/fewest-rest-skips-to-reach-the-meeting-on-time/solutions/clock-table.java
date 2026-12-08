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
            long[] upcoming = new long[n + 1];
            Arrays.fill(upcoming, unreachable);
            for (int j = 0; j <= i; j++) {
                if (best[j] == unreachable) continue;
                long arrive = best[j] + dist[i];
                long rested = isLast ? arrive : (arrive + speed - 1) / speed * speed;
                upcoming[j] = Math.min(upcoming[j], rested);
                upcoming[j + 1] = Math.min(upcoming[j + 1], arrive);
            }
            best = upcoming;
        }
        for (int j = 0; j <= n; j++) {
            if (best[j] <= limit) return j;
        }
        return -1;
    }
}
