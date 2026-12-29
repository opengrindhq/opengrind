class Solution {
    public long maxPower(int[] stations, int r, int k) {
        int n = stations.length;
        long[] power = new long[n];
        long best = Long.MAX_VALUE;
        for (int i = 0; i < n; i++) {
            for (int j = Math.max(0, i - r); j <= Math.min(n - 1, i + r); j++) power[i] += stations[j];
            best = Math.min(best, power[i]);
        }
        while (true) {
            long target = best + 1;
            long needed = stationsNeeded(target, power, r);
            if (needed > k) return best;  // a higher target never needs fewer stations
            best = target;
        }
    }

    // Walk left to right. A short city gets its missing stations as far right as their range
    // reaches, so they also help the cities after it.
    private static long stationsNeeded(long target, long[] power, int r) {
        int n = power.length;
        long[] now = power.clone();
        long[] built = new long[n];
        for (int i = 0; i < n; i++) {
            long shortBy = target - now[i];
            if (shortBy > 0) {
                int build = Math.min(n - 1, i + r);
                built[build] += shortBy;
                int first = build - r, last = Math.min(n - 1, build + r);
                for (int j = first; j <= last; j++) now[j] += shortBy;
            }
        }
        long total = 0;
        for (long count : built) total += count;
        return total;
    }
}
