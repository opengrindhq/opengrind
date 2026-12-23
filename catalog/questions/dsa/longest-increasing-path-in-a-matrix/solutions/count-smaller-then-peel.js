/**
 * @param {number[][]} matrix
 * @return {number}
 */
function longestIncreasingPath(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    const inside = (a, b) => a >= 0 && a < m && b >= 0 && b < n;
    // pending[i][j] counts the smaller neighbours that are not yet done with cell (i, j).
    const pending = Array.from({ length: m }, () => new Array(n).fill(0));
    // length[i][j] is the longest path that ends at (i, j), counting the cell itself.
    const length = Array.from({ length: m }, () => new Array(n).fill(1));
    const queue = [];
    let head = 0;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            for (const [di, dj] of dirs) {
                const a = i + di, b = j + dj;
                if (inside(a, b) && matrix[a][b] < matrix[i][j]) pending[i][j]++;
            }
            if (pending[i][j] === 0) queue.push([i, j]);
        }
    }
    let best = 1;
    while (head < queue.length) {
        const [i, j] = queue[head++];
        best = Math.max(best, length[i][j]);
        const larger = [];
        for (const [di, dj] of dirs) {
            const a = i + di, b = j + dj;
            if (inside(a, b) && matrix[a][b] > matrix[i][j]) larger.push([a, b]);
        }
        const offer = length[i][j] + 1;
        for (const [a, b] of larger) {
            const had = length[a][b];
            length[a][b] = Math.max(had, offer);
            pending[a][b]--;
            if (pending[a][b] === 0) queue.push([a, b]);
        }
    }
    return best;
}
