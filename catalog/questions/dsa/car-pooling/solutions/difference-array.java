class Solution {
    public boolean carPooling(int[][] trips, int capacity) {
        // change[km] is how many people board at km minus how many get off at km.
        int[] change = new int[1002];
        for (int[] trip : trips) {
            change[trip[1]] += trip[0];
            change[trip[2]] -= trip[0];
        }
        int load = 0;
        for (int km = 0; km <= 1000; km++) {
            load += change[km];
            if (load > capacity) {
                return false;
            }
        }
        return true;
    }
}
