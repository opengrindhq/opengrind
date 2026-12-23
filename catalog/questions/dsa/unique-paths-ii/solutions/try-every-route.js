/**
 * @param {number[][]} obstacleGrid
 * @return {number}
 */
function uniquePathsWithObstacles(obstacleGrid) {
    const rows = obstacleGrid.length;
    const cols = obstacleGrid[0].length;

    // How many routes run from this cell to the finish.
    function routes(row, col) {
        if (row === rows || col === cols || obstacleGrid[row][col] === 1) return 0;  // off the grid, or blocked
        if (row === rows - 1 && col === cols - 1) return 1;  // the finish: one route, which stops here
        let move = "down";
        const below = routes(row + 1, col);
        move = "right";
        const beside = routes(row, col + 1);
        return below + beside;
    }

    const answer = routes(0, 0);  // the start's count is every route
    return answer;
}
