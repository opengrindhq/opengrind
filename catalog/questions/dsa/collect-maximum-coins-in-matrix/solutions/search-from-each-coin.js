function maxCoins(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const coins = [];
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (matrix[r][c]) coins.push([r, c]);
        }
    }
    const dy = [1, -1, 0, 0], dx = [0, 0, 1, -1];
    let count = 0;
    for (const [r, c] of coins) {
        // Search outward through joined coins from this one until some coin lies on the edge.
        const seen = Array.from({length: m}, () => new Array(n).fill(false));
        seen[r][c] = true;
        const queue = [[r, c]];
        for (let head = 0; head < queue.length; head++) {
            const [y, x] = queue[head];
            if (y === 0 || x === 0 || y === m - 1 || x === n - 1) {
                count++;
                break;
            }
            for (let k = 0; k < 4; k++) {
                const ny = y + dy[k], nx = x + dx[k];
                if (matrix[ny][nx] && !seen[ny][nx]) {
                    seen[ny][nx] = true;
                    queue.push([ny, nx]);
                }
            }
        }
    }
    return count;
}
