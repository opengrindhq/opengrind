class Solution {
    public int uniquePathsWithObstacles(int[][] obstacleGrid) {
        int rows = obstacleGrid.length, cols = obstacleGrid[0].length;
        long[][] ways = new long[rows][cols];
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                if (obstacleGrid[row][col] == 1) continue;  // blocked: no route may step here, so its count stays 0
                if (row == 0 && col == 0) {
                    ways[row][col] = 1;  // the start: the robot is already here
                    continue;
                }
                long above = row > 0 ? ways[row - 1][col] : 0;  // routes whose last move is down
                long left = col > 0 ? ways[row][col - 1] : 0;  // routes whose last move is right
                ways[row][col] = above + left;
            }
        }
        return (int) ways[rows - 1][cols - 1];
    }
}
