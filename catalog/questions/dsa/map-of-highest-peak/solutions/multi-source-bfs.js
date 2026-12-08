/**
 * @param {number[][]} isWater
 * @return {number[][]}
 */
function highestPeak(isWater) {
    const m = isWater.length, n = isWater[0].length;
    const height = Array.from({ length: m }, () => Array(n).fill(-1));
    const frontier = [];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (isWater[i][j] === 1) {
                height[i][j] = 0;
                frontier.push([i, j]);
            }
        }
    }
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    // Reading the queue by index avoids the cost of shifting it on every pop.
    for (let head = 0; head < frontier.length; head++) {
        const [i, j] = frontier[head];
        for (const [di, dj] of dirs) {
            const x = i + di, y = j + dj;
            if (x >= 0 && x < m && y >= 0 && y < n && height[x][y] === -1) {
                height[x][y] = height[i][j] + 1;
                frontier.push([x, y]);
            }
        }
    }
    return height;
}
