function maxCoins(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const seen = Array.from({length: m}, () => new Array(n).fill(false));
    const queue = [];
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (matrix[r][c] && (r === 0 || c === 0 || r === m - 1 || c === n - 1)) {
                seen[r][c] = true;
                queue.push([r, c]);
            }
        }
    }
    const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && matrix[nr][nc] && !seen[nr][nc]) {
                seen[nr][nc] = true;
                queue.push([nr, nc]);
            }
        }
    }
    return queue.length;
}
