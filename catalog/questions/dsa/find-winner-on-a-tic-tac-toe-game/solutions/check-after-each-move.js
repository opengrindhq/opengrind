/**
 * @param {number[][]} moves
 * @return {string}
 */
function tictactoe(moves) {
    const board = [["", "", ""], ["", "", ""], ["", "", ""]];
    for (let i = 0; i < moves.length; i++) {
        const [row, col] = moves[i];
        const mark = i % 2 === 0 ? "X" : "O";
        board[row][col] = mark;
        const rowWin = board[row][0] === mark && board[row][1] === mark && board[row][2] === mark;
        const colWin = board[0][col] === mark && board[1][col] === mark && board[2][col] === mark;
        const mainWin = row === col && board[0][0] === mark && board[1][1] === mark && board[2][2] === mark;
        const antiWin = row + col === 2 && board[0][2] === mark && board[1][1] === mark && board[2][0] === mark;
        if (rowWin || colWin || mainWin || antiWin) return mark === "X" ? "A" : "B";
    }
    return moves.length === 9 ? "Draw" : "Pending";
}
