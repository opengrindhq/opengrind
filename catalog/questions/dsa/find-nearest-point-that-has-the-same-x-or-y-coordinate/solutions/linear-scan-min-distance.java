class Solution {
    public int nearestValidPoint(int x, int y, int[][] points) {
        int bestDist = -1;
        int bestIdx = -1;
        for (int i = 0; i < points.length; i++) {
            int px = points[i][0];
            int py = points[i][1];
            if (px == x || py == y) {
                int dist = Math.abs(px - x) + Math.abs(py - y);
                if (bestIdx == -1 || dist < bestDist) {
                    bestDist = dist;
                    bestIdx = i;
                }
            }
        }
        return bestIdx;
    }
}
