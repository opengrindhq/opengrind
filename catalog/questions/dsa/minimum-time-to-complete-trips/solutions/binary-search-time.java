class Solution {
    public long minimumTime(int[] time, int totalTrips) {
        int fastest = Integer.MAX_VALUE;
        for (int t : time) fastest = Math.min(fastest, t);
        long lo = 1;
        long hi = (long) fastest * totalTrips;
        while (lo < hi) {
            long mid = lo + (hi - lo) / 2;
            long trips = 0;
            for (int t : time) trips += mid / t;
            if (trips >= totalTrips) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }
}
