/**
 * @param {number[][]} board
 * @return {number}
 */
function movesToChessboard(board) {
    const n = board.length;
    const half = Math.floor(n / 2);
    // Every row must be the top row or its opposite. The row's first cell says which.
    for (let i = 0; i < n; i++)
        for (let j = 0; j < n; j++)
            if ((board[i][j] ^ board[i][0] ^ board[0][j] ^ board[0][0]) !== 0) return -1;
    const lineMoves = (values) => {
        let ones = 0;
        let mismatch0 = 0; // places that differ from 0, 1, 0, 1, ...
        for (let place = 0; place < n; place++) {
            ones += values[place];
            if (values[place] !== place % 2) mismatch0++;
        }
        const mismatch1 = n - mismatch0; // places that differ from 1, 0, 1, 0, ...
        let swaps;
        if (n % 2 === 0) {
            if (ones !== half) return -1;
            swaps = Math.min(mismatch0, mismatch1) / 2;
        } else if (ones === half) {
            swaps = mismatch0 / 2;
        } else if (ones === half + 1) {
            swaps = mismatch1 / 2;
        } else {
            return -1;
        }
        return swaps;
    };
    const rows = lineMoves(board.map((row) => row[0]));
    const cols = lineMoves(board[0]);
    if (rows < 0 || cols < 0) return -1;
    return rows + cols;
}
