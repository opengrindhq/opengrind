class Solution {
    public int firstDayBeenInAllRooms(int[] nextVisit) {
        long mod = 1_000_000_007L;
        int n = nextVisit.length;
        long[] firstDay = new long[n]; // the day each room is first visited
        for (int i = 0; i + 1 < n; i++) {
            int back = nextVisit[i];
            // The trip from back to i took this many days the first time, and takes the same again.
            // Add mod first: after earlier remainders, the difference can be negative.
            long repeat = (firstDay[i] - firstDay[back] + mod) % mod;
            // One day to go back, the repeated trip, and one day to step on.
            long arrive = (firstDay[i] + 1 + repeat + 1) % mod;
            firstDay[i + 1] = arrive;
        }
        return (int) firstDay[n - 1];
    }
}
