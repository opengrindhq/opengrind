class Solution {
    public int minTrips(int[] weights, int k) {
        int trips = 1;
        long load = 0;
        for (int w : weights) {
            if (load + w > k) {
                trips++;
                load = w;
            } else {
                load += w;
            }
        }
        return trips;
    }
}
