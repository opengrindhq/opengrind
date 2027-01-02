class Solution {
    public int firstDayBeenInAllRooms(int[] nextVisit) {
        long mod = 1_000_000_007L;
        int n = nextVisit.length;
        long[] visits = new long[n];
        int room = 0;
        long day = 0;
        while (true) {
            visits[room] += 1;
            long count = visits[room]; // today's visit included
            if (room == n - 1) {
                return (int) (day % mod);
            }
            if (count % 2 == 1) {
                room = nextVisit[room];
            } else {
                room = room + 1;
            }
            day += 1;
        }
    }
}
