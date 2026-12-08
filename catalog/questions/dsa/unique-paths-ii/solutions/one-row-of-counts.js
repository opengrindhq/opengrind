/**
 * @param {number[][]} obstacleGrid
 * @return {number}
 */
function uniquePathsWithObstacles(obstacleGrid) {
    const cols = obstacleGrid[0].length;
    const ways = new Array(cols).fill(0);
    for (let row = 0; row < obstacleGrid.length; row++) {
        for (let col = 0; col < cols; col++) {
            if (obstacleGrid[row][col] === 1) ways[col] = 0;
            else if (row === 0 && col === 0) ways[col] = 1;
            else if (col > 0) ways[col] += ways[col - 1];
        }
    }
    return ways[cols - 1];
}
