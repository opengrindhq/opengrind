function maxCoins(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const seen = Array.from({length: m}, () => new Array(n).fill(false));
    const queue = [];
    // Every coin on the edge can be collected first, so all of them start in the queue.
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (matrix[r][c] && (r === 0 || c === 0 || r === m - 1 || c === n - 1)) {
                seen[r][c] = true;
                queue.push([r, c]);
            }
        }
    }
    const dy = [1, -1, 0, 0], dx = [0, 0, 1, -1];
    let count = 0;
    for (let head = 0; head < queue.length; head++) {
        const [y, x] = queue[head];
        count++;
        // Coins on its four sides that aren't collected yet can be collected now.
        for (let k = 0; k < 4; k++) {
            const ny = y + dy[k], nx = x + dx[k];
            if (ny >= 0 && ny < m && nx >= 0 && nx < n && matrix[ny][nx] && !seen[ny][nx]) {
                seen[ny][nx] = true;
                queue.push([ny, nx]);
            }
        }
    }
    return count;
}
