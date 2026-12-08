function knightTour(n, m) {
    const DR = [1, 2, 2, 1, -1, -2, -2, -1];
    const DC = [2, 1, -1, -2, -2, -1, 1, 2];
    const board = Array.from({ length: n }, () => new Array(m).fill(0));

    const isFree = (r, c) => r >= 0 && r < n && c >= 0 && c < m && board[r][c] === 0;
    const openMoves = (r, c) => {
        let count = 0;
        for (let k = 0; k < 8; k++) if (isFree(r + DR[k], c + DC[k])) count++;
        return count;
    };

    function extend(r, c, step) {
        if (step > n * m) return true;
        const options = [];
        for (let k = 0; k < 8; k++) {
            const nr = r + DR[k], nc = c + DC[k];
            if (isFree(nr, nc)) options.push([openMoves(nr, nc), nr, nc]);
        }
        options.sort((a, b) => a[0] - b[0] || a[1] - b[1] || a[2] - b[2]);
        for (const [, nr, nc] of options) {
            board[nr][nc] = step;
            if (extend(nr, nc, step + 1)) return true;
            board[nr][nc] = 0;
        }
        return false;
    }

    board[0][0] = 1;
    if (extend(0, 0, 2)) return board;
    return Array.from({ length: n }, () => new Array(m).fill(-1));
}
