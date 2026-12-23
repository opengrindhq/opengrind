/**
 * @param {number[][]} obstacleGrid
 * @return {number}
 */
function uniquePathsWithObstacles(obstacleGrid) {
    const rows = obstacleGrid.length;
    const cols = obstacleGrid[0].length;
    const ways = Array.from({ length: rows }, () => new Array(cols).fill(0));
    for (let row = 0; row < rows; row++) {
        for (let col = 0; col < cols; col++) {
            if (obstacleGrid[row][col] === 1) continue;  // blocked: no route may step here, so its count stays 0
            if (row === 0 && col === 0) {
                ways[row][col] = 1;  // the start: the robot is already here
                continue;
            }
            const above = row > 0 ? ways[row - 1][col] : 0;  // routes whose last move is down
            const left = col > 0 ? ways[row][col - 1] : 0;  // routes whose last move is right
            ways[row][col] = above + left;
        }
    }
    return ways[rows - 1][cols - 1];
}
