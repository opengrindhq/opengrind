function pathsWithMaxScore(board) {
    const MOD = 1000000007;
    const n = board.length;
    // best: best score of a route from S to each cell (-1 if none); ways: routes reaching that best score
    const best = Array.from({length: n}, () => new Array(n).fill(-1));
    const ways = Array.from({length: n}, () => new Array(n).fill(0));
    best[n - 1][n - 1] = 0;
    ways[n - 1][n - 1] = 1;
    const steps = [[1, 0], [0, 1], [1, 1]];
    for (let r = n - 1; r >= 0; r--) {
        for (let c = n - 1; c >= 0; c--) {
            if ((r === n - 1 && c === n - 1) || board[r][c] === 'X') continue;
            let top = -1, count = 0;
            for (const [dr, dc] of steps) {
                const pr = r + dr, pc = c + dc;
                if (pr < n && pc < n && best[pr][pc] >= 0) {
                    if (best[pr][pc] > top) {
                        top = best[pr][pc];
                        count = ways[pr][pc];
                    } else if (best[pr][pc] === top) {
                        count = (count + ways[pr][pc]) % MOD;
                    }
                }
            }
            if (top >= 0) {
                const cell = board[r][c];
                best[r][c] = top + (cell >= '1' && cell <= '9' ? Number(cell) : 0);
                ways[r][c] = count;
            }
        }
    }
    return best[0][0] < 0 ? [0, 0] : [best[0][0], ways[0][0]];
}
