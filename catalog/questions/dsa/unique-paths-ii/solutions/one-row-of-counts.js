/**
 * @param {number[][]} obstacleGrid
 * @return {number}
 */
function uniquePathsWithObstacles(obstacleGrid) {
    const rows = obstacleGrid.length;
    const cols = obstacleGrid[0].length;
    const ways = new Array(cols).fill(0);
    for (let row = 0; row < rows; row++) {
        for (let col = 0; col < cols; col++) {
            const above = ways[col];  // not yet written this pass: still the row above's count
            if (obstacleGrid[row][col] === 1) {
                ways[col] = 0;  // blocked: wipe the count from above
            } else if (row === 0 && col === 0) {
                ways[col] = 1;  // the start: the robot is already here
            } else if (col > 0) {
                const left = ways[col - 1];  // already written this pass: this row's count
                ways[col] = above + left;
            }
        }
    }
    return ways[cols - 1];
}
