/**
 * @param {number[][]} moves
 * @return {string}
 */
function tictactoe(moves) {
    const rows = [0, 0, 0];
    const cols = [0, 0, 0];
    let diagonal = 0;
    let antiDiagonal = 0;
    for (let i = 0; i < moves.length; i++) {
        const [row, col] = moves[i];
        const mark = i % 2 === 0 ? "X" : "O";
        const step = mark === "X" ? 1 : -1;
        rows[row] += step;
        cols[col] += step;
        if (row === col) diagonal += step;
        if (row + col === 2) antiDiagonal += step;
        const totals = [rows[row], cols[col], diagonal, antiDiagonal];
        if (totals.includes(3)) return "A";
        if (totals.includes(-3)) return "B";
    }
    return moves.length === 9 ? "Draw" : "Pending";
}
