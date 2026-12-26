class Solution {
    public long closestPair(int[][] points) {
        long best = -1;
        int n = points.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                long dx = points[i][0] - points[j][0], dy = points[i][1] - points[j][1];
                long d = dx * dx + dy * dy;
                if (best < 0 || d < best) best = d;
            }
        }
        return best;
    }
}
