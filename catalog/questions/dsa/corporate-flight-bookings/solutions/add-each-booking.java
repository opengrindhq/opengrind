class Solution {
    public int[] corpFlightBookings(int[][] bookings, int n) {
        int[] answer = new int[n];
        for (int[] booking : bookings) {
            int first = booking[0], last = booking[1], seats = booking[2];
            for (int flight = first; flight <= last; flight++) {
                answer[flight - 1] += seats;
            }
        }
        return answer;
    }
}
