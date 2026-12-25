function longestLine(mat) {
    const m = mat.length;
    const n = mat[0].length;
    const directions = [[0, 1], [1, 0], [1, 1], [1, -1]]; // across, down, down-right, down-left
    let best = 0;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (mat[i][j] !== 1) continue;
            const lengths = []; // one length for each direction, from this cell
            for (const [di, dj] of directions) {
                let length = 0;
                let r = i;
                let c = j;
                while (0 <= r && r < m && 0 <= c && c < n && mat[r][c] === 1) {
                    length++;
                    r += di;
                    c += dj;
                }
                lengths.push(length);
            }
            best = Math.max(best, ...lengths);
        }
    }
    return best;
}
