class Solution {
    public int minimumTotal(int[][] triangle) {
        int rows = triangle.length;
        int[] best = triangle[rows - 1].clone();
        for (int r = rows - 2; r >= 0; r--) {
            for (int j = 0; j <= r; j++) {
                best[j] = triangle[r][j] + Math.min(best[j], best[j + 1]);
            }
        }
        return best[0];
    }
}
