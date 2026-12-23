function isValidSudoku(board) {
    for (let r = 0; r < 9; r++) {
        for (let c = 0; c < 9; c++) {
            const value = board[r][c];
            if (value === '.') continue;
            let rowHits = 0, colHits = 0, boxHits = 0;
            const top = 3 * Math.floor(r / 3), left = 3 * Math.floor(c / 3);
            for (let k = 0; k < 9; k++) {
                if (board[r][k] === value) rowHits++;
                if (board[k][c] === value) colHits++;
                if (board[top + Math.floor(k / 3)][left + k % 3] === value) boxHits++;
            }
            if (rowHits > 1 || colHits > 1 || boxHits > 1) return false;
        }
    }
    return true;
}
