class Solution {
    public int[] corpFlightBookings(int[][] bookings, int n) {
        // Index f is flight f, and index 0 stays unused. Slot n + 1 is for bookings that end at flight n.
        int[] diff = new int[n + 2];
        for (int[] booking : bookings) {
            int first = booking[0], last = booking[1], seats = booking[2];
            diff[first] += seats;
            int after = last + 1; // the first flight the booking doesn't cover
            diff[after] -= seats;
        }
        int[] answer = new int[n];
        int total = 0;
        for (int flight = 1; flight <= n; flight++) {
            total += diff[flight];
            answer[flight - 1] = total;
        }
        return answer;
    }
}
