class Solution {
    private int[][] obstacleGrid;
    private int rows;
    private int cols;

    public int uniquePathsWithObstacles(int[][] obstacleGrid) {
        this.obstacleGrid = obstacleGrid;
        rows = obstacleGrid.length;
        cols = obstacleGrid[0].length;
        int answer = routes(0, 0);  // the start's count is every route
        return answer;
    }

    // How many routes run from this cell to the finish.
    private int routes(int row, int col) {
        if (row == rows || col == cols || obstacleGrid[row][col] == 1) return 0;  // off the grid, or blocked
        if (row == rows - 1 && col == cols - 1) return 1;  // the finish: one route, which stops here
        String move = "down";
        int below = routes(row + 1, col);
        move = "right";
        int beside = routes(row, col + 1);
        return below + beside;
    }
}
