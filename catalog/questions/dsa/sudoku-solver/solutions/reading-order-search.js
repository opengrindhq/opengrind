/**
 * @param {string[][]} board
 * @return {void} Do not return anything, modify board in-place instead.
 */
function solveSudoku(board) {
    const blanks = [];
    for (let r = 0; r < 9; r++) {
        for (let c = 0; c < 9; c++) {
            if (board[r][c] === '.') blanks.push([r, c]);
        }
    }
    const fill = (k) => {
        if (k === blanks.length) return true;
        const [r, c] = blanks[k];
        const top = 3 * Math.floor(r / 3), left = 3 * Math.floor(c / 3);  // the corner of its box
        const used = new Set();
        for (let i = 0; i < 9; i++) {
            used.add(board[r][i]);
            used.add(board[i][c]);
            used.add(board[top + Math.floor(i / 3)][left + i % 3]);
        }
        const options = [...'123456789'].filter((d) => !used.has(d));
        for (const d of options) {
            board[r][c] = d;
            if (fill(k + 1)) return true;
        }
        // Every digit that fits here has failed: leave it blank and go back.
        board[r][c] = '.';
        return false;
    };
    fill(0);
}
