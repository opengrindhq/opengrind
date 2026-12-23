class Solution {
    public int minimumTotal(int[][] triangle) {
        int rows = triangle.length;
        // Each cell ends up holding the smallest total from its number down to the bottom row.
        int[][] totals = new int[rows][];
        for (int r = 0; r < rows; r++) {
            totals[r] = triangle[r].clone();
        }
        for (int r = rows - 2; r >= 0; r--) {
            for (int j = 0; j <= r; j++) {
                int number = triangle[r][j];
                int below = totals[r + 1][j];
                int right = totals[r + 1][j + 1];
                int smaller = Math.min(below, right);
                totals[r][j] = number + smaller;
            }
        }
        return totals[0][0];
    }
}
