/**
 * @param {number} n
 * @param {number} m
 * @return {number}
 */
function tilingRectangle(n, m) {
    // The last row is the lowest, and 0 is an empty cell.
    const empty = Array.from({ length: n }, () => new Array(m).fill(0));
    let best = n * m + 1;

    function search(board, count) {
        let r = n - 1;
        let c = 0;
        while (r >= 0 && board[r][c] !== 0) {
            c++;
            if (c === m) {
                c = 0;
                r--;
            }
        }
        if (r < 0) {
            best = Math.min(best, count);
            return;
        }
        let run = 0;
        while (c + run < m && board[r][c + run] === 0) {
            run++;
        }
        for (let side = Math.min(run, r + 1); side >= 1; side--) {
            const after = board.map((row) => row.slice());
            for (let i = r - side + 1; i <= r; i++) {
                for (let j = c; j < c + side; j++) after[i][j] = count + 1;
            }
            search(after, count + 1);
        }
    }

    search(empty, 0);
    return best;
}
