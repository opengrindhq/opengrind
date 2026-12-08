class Solution {
    public long repairCars(int[] ranks, int cars) {
        // Count mechanics by rank: there are at most 100 ranks, however many mechanics there are.
        long[] count = new long[101];
        long fastest = 100;
        for (int r : ranks) {
            count[r]++;
            fastest = Math.min(fastest, r);
        }
        long low = 0, high = fastest * cars * cars;  // the fastest mechanic doing every car alone always works
        while (low < high) {
            long mid = low + (high - low) / 2;
            long done = 0;
            for (int r = 1; r <= 100; r++) {
                if (count[r] > 0) done += count[r] * isqrt(mid / r);
            }
            if (done >= cars) high = mid;
            else low = mid + 1;
        }
        return low;
    }

    private static long isqrt(long x) {
        long s = (long) Math.sqrt((double) x);
        while (s * s > x) s--;
        while ((s + 1) * (s + 1) <= x) s++;
        return s;
    }
}
