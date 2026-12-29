class Solution {
    public int minimumDistance(int[][] points) {
        int n = points.length;
        int best = Integer.MAX_VALUE;
        for (int removed = 0; removed < n; removed++) {
            // widest is the distance of the two remaining points that are farthest apart.
            int widest = 0;
            for (int i = 0; i < n; i++) {
                if (i == removed) continue;
                for (int j = 0; j < n; j++) {
                    if (j == removed) continue;
                    int distance = Math.abs(points[i][0] - points[j][0]) + Math.abs(points[i][1] - points[j][1]);
                    widest = Math.max(widest, distance);
                }
            }
            best = Math.min(best, widest);
        }
        return best;
    }
}
