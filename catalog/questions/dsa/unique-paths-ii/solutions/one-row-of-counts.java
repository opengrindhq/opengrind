class Solution {
    public int uniquePathsWithObstacles(int[][] obstacleGrid) {
        int rows = obstacleGrid.length, cols = obstacleGrid[0].length;
        long[] ways = new long[cols];
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                long above = ways[col];  // not yet written this pass: still the row above's count
                if (obstacleGrid[row][col] == 1) {
                    ways[col] = 0;  // blocked: wipe the count from above
                } else if (row == 0 && col == 0) {
                    ways[col] = 1;  // the start: the robot is already here
                } else if (col > 0) {
                    long left = ways[col - 1];  // already written this pass: this row's count
                    ways[col] = above + left;
                }
            }
        }
        return (int) ways[cols - 1];
    }
}
