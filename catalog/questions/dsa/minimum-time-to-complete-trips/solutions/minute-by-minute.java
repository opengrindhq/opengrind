class Solution {
    public long minimumTime(int[] time, int totalTrips) {
        // Try every minute in turn, counting the trips finished by then.
        long minute = 0;
        while (true) {
            minute++;
            long trips = 0;
            for (int tripTime : time) trips += minute / tripTime;
            if (trips >= totalTrips) return minute;
        }
    }
}
