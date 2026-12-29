class Solution {
    public double largestTriangleArea(int[][] points) {
        double best = 0.0;
        int n = points.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int dx1 = points[j][0] - points[i][0], dy1 = points[j][1] - points[i][1];
                    int dx2 = points[k][0] - points[i][0], dy2 = points[k][1] - points[i][1];
                    int cross = dx1 * dy2 - dx2 * dy1;
                    double area = Math.abs(cross) / 2.0;
                    best = Math.max(best, area);
                }
            }
        }
        return best;
    }
}
