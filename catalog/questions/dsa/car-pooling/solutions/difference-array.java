class Solution {
    public boolean carPooling(int[][] trips, int capacity) {
        // The road ends at the farthest drop-off.
        int last = 0;
        for (int[] trip : trips) {
            last = Math.max(last, trip[2]);
        }
        // change[km] is how many people board at km minus how many get off at km.
        int[] change = new int[last + 1];
        for (int[] trip : trips) {
            int passengers = trip[0], start = trip[1], end = trip[2];
            change[start] += passengers;
            change[end] -= passengers;
        }
        int load = 0;
        for (int km = 0; km <= last; km++) {
            load += change[km];
            if (load > capacity) {
                return false;
            }
        }
        return true;
    }
}
