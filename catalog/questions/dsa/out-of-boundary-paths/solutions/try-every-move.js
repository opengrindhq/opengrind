function findPaths(m, n, maxMove, startRow, startColumn) {
    const MOD = 1000000007;
    const MOVES = {down: [1, 0], up: [-1, 0], right: [0, 1], left: [0, -1]};

    function walk(r, c, movesLeft) {
        let exits = 0; // moves from this cell that leave the grid: each ends one path
        let onward = 0; // paths that stay on now and leave on a later move
        for (const way in MOVES) {
            const [dr, dc] = MOVES[way];
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= m || nc < 0 || nc >= n) exits++;
            else if (movesLeft > 1) onward += walk(nr, nc, movesLeft - 1);
        }
        const total = (exits + onward) % MOD;
        return total;
    }

    if (maxMove === 0) return 0;
    const answer = walk(startRow, startColumn, maxMove);
    return answer;
}
