/**
 * @param {number[][]} board
 * @return {number}
 */
function movesToChessboard(board) {
    const n = board.length;
    const half = Math.floor(n / 2);
    for (let i = 0; i < n; i++)
        for (let j = 0; j < n; j++)
            if ((board[i][j] ^ board[i][0] ^ board[0][j] ^ board[0][0]) !== 0) return -1;
    const lineMoves = (values) => {
        let ones = 0, mismatch0 = 0;
        for (let i = 0; i < n; i++) {
            ones += values[i];
            if (values[i] !== i % 2) mismatch0++;
        }
        if (n % 2 === 0) {
            if (ones !== half) return -1;
            return Math.min(mismatch0, n - mismatch0) / 2;
        }
        if (ones === half) return mismatch0 / 2;
        if (ones === half + 1) return (n - mismatch0) / 2;
        return -1;
    };
    const rows = lineMoves(board.map((row) => row[0]));
    const cols = lineMoves(board[0]);
    if (rows < 0 || cols < 0) return -1;
    return rows + cols;
}
