class Solution {
    public long minimumTime(int[] time, int totalTrips) {
        int fastest = Integer.MAX_VALUE;
        for (int tripTime : time) fastest = Math.min(fastest, tripTime);
        // The fastest bus alone reaches the target by this time, so the answer is no larger.
        long low = 1;
        long high = (long) fastest * totalTrips;
        while (low < high) {
            long mid = low + (high - low) / 2;
            // A bus finishes one trip for each whole trip time that fits into mid.
            long trips = 0;
            for (int tripTime : time) trips += mid / tripTime;
            if (trips >= totalTrips) {
                high = mid;  // mid is enough, so every later time is too; mid may still be the least
            } else {
                low = mid + 1;  // mid is too early, so every earlier time is too
            }
        }
        return low;
    }
}
