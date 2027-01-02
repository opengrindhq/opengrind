class Solution {
    public int minimumIncrements(int[] nums, int[] target) {
        int k = target.length;
        int full = (1 << k) - 1;
        long INF = Long.MAX_VALUE / 4;
        long[] lcmOf = new long[full + 1];
        lcmOf[0] = 1;
        for (int group = 1; group <= full; group++) {
            int rest = group & (group - 1);
            int low = Integer.numberOfTrailingZeros(group);
            long a = lcmOf[rest], t = target[low];
            lcmOf[group] = a / gcd(a, t) * t;
        }
        long[] best = new long[full + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int value : nums) {
            long[] cost = new long[full + 1];
            for (int group = 0; group <= full; group++) {
                cost[group] = (lcmOf[group] - value % lcmOf[group]) % lcmOf[group];
            }
            long[] upcoming = best.clone();
            for (int served = 0; served <= full; served++) {
                if (best[served] == INF) continue;
                int freeBits = full ^ served;
                for (int group = freeBits; group > 0; group = (group - 1) & freeBits) {
                    int covered = served | group;
                    long total = best[served] + cost[group];
                    long kept = Math.min(upcoming[covered], total);
                    upcoming[covered] = kept;
                }
            }
            best = upcoming;
        }
        return (int) best[full];
    }

    private static long gcd(long a, long b) {
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
