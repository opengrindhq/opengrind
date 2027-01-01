function pathsWithMaxScore(board) {
    const MOD = 1000000007;
    const n = board.length;
    // One spare row and column of -1 and 0, so a cell on the edge needs no special case.
    // best: best score from S to each cell, -1 if none; ways: routes that reach that best score
    const best = Array.from({length: n + 1}, () => new Array(n + 1).fill(-1));
    const ways = Array.from({length: n + 1}, () => new Array(n + 1).fill(0));
    best[n - 1][n - 1] = 0;
    ways[n - 1][n - 1] = 1;
    for (let r = n - 1; r >= 0; r--) {
        for (let c = n - 1; c >= 0; c--) {
            const cell = board[r][c];
            if (cell === 'X' || (r === n - 1 && c === n - 1)) continue;
            const below = best[r + 1][c], right = best[r][c + 1], diagonal = best[r + 1][c + 1];
            const top = Math.max(below, right, diagonal);
            if (top < 0) continue;
            const value = cell >= '1' && cell <= '9' ? Number(cell) : 0;
            const fromBelow = below === top ? ways[r + 1][c] : 0;
            const fromRight = right === top ? ways[r][c + 1] : 0;
            const fromDiagonal = diagonal === top ? ways[r + 1][c + 1] : 0;
            best[r][c] = top + value;
            ways[r][c] = (fromBelow + fromRight + fromDiagonal) % MOD;
        }
    }
    return best[0][0] < 0 ? [0, 0] : [best[0][0], ways[0][0]];
}
