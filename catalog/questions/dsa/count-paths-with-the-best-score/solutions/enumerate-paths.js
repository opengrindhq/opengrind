function pathsWithMaxScore(board) {
    const MOD = 1000000007;
    const MOVES = [[-1, 0], [0, -1], [-1, -1]];
    const n = board.length;
    let best = -1; // the best score so far, -1 if no route has reached E
    let ways = 0; // how many routes reach it

    function walk(r, c, score) {
        if (r === 0 && c === 0) {
            const total = score; // a finished route
            if (total > best) {
                best = total;
                ways = 1;
            } else if (total === best) {
                ways++;
            }
            return;
        }
        for (const [dr, dc] of MOVES) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nc >= 0 && board[nr][nc] !== 'X') {
                const cell = board[nr][nc];
                walk(nr, nc, score + (cell >= '1' && cell <= '9' ? Number(cell) : 0));
            }
        }
    }

    walk(n - 1, n - 1, 0);
    return best < 0 ? [0, 0] : [best, ways % MOD];
}
