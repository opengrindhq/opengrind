/**
 * @param {number} n
 * @return {string[][]}
 */
function solveNQueens(n) {
    const boards = [];
    const columns = new Array(n).fill(0);
    const usedCols = new Array(n).fill(false);
    const usedDiag = new Array(2 * n).fill(false);
    const usedAnti = new Array(2 * n).fill(false);

    function place(row) {
        if (row === n) {
            boards.push(columns.map((c) => '.'.repeat(c) + 'Q' + '.'.repeat(n - c - 1)));
            return;
        }
        for (let col = 0; col < n; col++) {
            const diag = row - col + n - 1;
            const anti = row + col;
            if (usedCols[col] || usedDiag[diag] || usedAnti[anti]) continue;
            columns[row] = col;
            usedCols[col] = usedDiag[diag] = usedAnti[anti] = true;
            place(row + 1);
            usedCols[col] = usedDiag[diag] = usedAnti[anti] = false;
        }
    }

    place(0);
    return boards;
}
