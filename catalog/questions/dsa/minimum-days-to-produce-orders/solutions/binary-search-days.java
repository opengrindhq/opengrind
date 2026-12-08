class Solution {
    public long minDays(int[] times, long orders) {
        int minT = Integer.MAX_VALUE;
        for (int t : times) minT = Math.min(minT, t);
        long lo = 1, hi = (long) minT * orders;
        while (lo < hi) {
            long mid = lo + (hi - lo) / 2;
            long made = 0;
            for (int t : times) {
                made += mid / t;
                if (made >= orders) break;
            }
            if (made >= orders) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
}
