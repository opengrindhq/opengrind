class Solution {
    public int kCenters(int[][] dist, int k) {
        int n = dist.length;
        int best = Integer.MAX_VALUE;
        for (int mask = 1; mask < (1 << n); mask++) {
            if (Integer.bitCount(mask) != k) continue;
            int worst = 0;
            for (int city = 0; city < n; city++) {
                int nearest = Integer.MAX_VALUE;
                for (int s = 0; s < n; s++) {
                    if ((mask >> s & 1) == 1) nearest = Math.min(nearest, dist[city][s]);
                }
                worst = Math.max(worst, nearest);
            }
            best = Math.min(best, worst);
        }
        return best;
    }
}
