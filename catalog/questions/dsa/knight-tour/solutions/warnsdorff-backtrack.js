function knightTour(n, m) {
    const moves = [[1, 2], [2, 1], [2, -1], [1, -2], [-1, -2], [-2, -1], [-2, 1], [-1, 2]];
    const board = Array.from({ length: n }, () => new Array(m).fill(0));
    const total = n * m;

    // The squares one jump from (r, c) that hold no label yet.
    function unused(r, c) {
        const squares = [];
        for (const [dr, dc] of moves) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && board[nr][nc] === 0) squares.push([nr, nc]);
        }
        return squares;
    }

    function extend(r, c, step) {
        if (step > total) return true;
        const options = unused(r, c).map(([nr, nc]) => [unused(nr, nc).length, nr, nc]);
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
