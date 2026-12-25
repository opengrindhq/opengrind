/**
 * @param {number[][]} isWater
 * @return {number[][]}
 */
function highestPeak(isWater) {
    const m = isWater.length, n = isWater[0].length;
    const height = Array.from({ length: m }, () => Array(n).fill(-1));
    const queue = [];
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (isWater[r][c] === 1) {
                height[r][c] = 0;
                queue.push([r, c]);
            }
        }
    }
    let head = 0; // the front of the queue
    while (head < queue.length) {
        const [r, c] = queue[head];
        head++;
        const limit = height[r][c] + 1; // the most a neighbour can be
        for (const [nr, nc] of [[r + 1, c], [r - 1, c], [r, c + 1], [r, c - 1]]) {
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && height[nr][nc] === -1) {
                height[nr][nc] = limit;
                queue.push([nr, nc]);
            }
        }
    }
    return height;
}
