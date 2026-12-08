class Solution {
    public int uniquePathsWithObstacles(int[][] obstacleGrid) {
        int cols = obstacleGrid[0].length;
        long[] ways = new long[cols];
        for (int row = 0; row < obstacleGrid.length; row++) {
            for (int col = 0; col < cols; col++) {
                if (obstacleGrid[row][col] == 1) ways[col] = 0;
                else if (row == 0 && col == 0) ways[col] = 1;
                else if (col > 0) ways[col] += ways[col - 1];
            }
        }
        return (int) ways[cols - 1];
    }
}
