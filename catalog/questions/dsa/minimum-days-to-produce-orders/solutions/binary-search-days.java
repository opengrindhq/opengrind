class Solution {
    public long minDays(int[] times, long orders) {
        int minT = Integer.MAX_VALUE;
        for (int t : times) minT = Math.min(minT, t);
        // The fastest machine alone fills the order by day hi, so the answer is no later.
        long lo = 1, hi = (long) minT * orders;
        while (lo < hi) {
            long mid = lo + (hi - lo) / 2;
            long made = 0;
            for (int i = 0; i < times.length; i++) {
                made += mid / times[i];     // whole items machine i has finished by day mid
                if (made >= orders) break;  // already enough, so the other machines needn't be counted
            }
            if (made >= orders) hi = mid;  // every later day is enough too; mid may still be the first
            else lo = mid + 1;             // every earlier day is too early as well
        }
        return lo;
    }
}
