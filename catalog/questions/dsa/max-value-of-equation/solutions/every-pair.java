class Solution {
    public int findMaxValueOfEquation(int[][] points, int k) {
        int best = Integer.MIN_VALUE;
        int n = points.length;
        for (int i = 0; i < n; i++) {
            int xi = points[i][0], yi = points[i][1];
            for (int j = i + 1; j < n; j++) {
                int xj = points[j][0], yj = points[j][1];
                int gap = xj - xi;
                if (gap > k) break; // x only grows, so every later point is too far as well
                int value = yi + yj + gap;
                best = Math.max(best, value);
            }
        }
        return best;
    }
}
