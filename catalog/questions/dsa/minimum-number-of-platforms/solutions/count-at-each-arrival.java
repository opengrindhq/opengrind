class Solution {
    public int minPlatforms(int[] arrival, int[] departure) {
        int best = 0;
        for (int t : arrival) {
            int present = 0;
            for (int k = 0; k < arrival.length; k++) {
                if (arrival[k] <= t && t <= departure[k]) present++;
            }
            best = Math.max(best, present);
        }
        return best;
    }
}
