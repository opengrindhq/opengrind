/**
 * @param {character[][]} board
 * @return {void}
 */
function solve(board) {
    const m = board.length, n = board[0].length;
    // Mark, with a temporary symbol, every O that can reach the edge.
    const stack = [];
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            const onEdge = r === 0 || r === m - 1 || c === 0 || c === n - 1;
            if (onEdge && board[r][c] === "O") {
                board[r][c] = "#";
                stack.push([r, c]);
            }
        }
    }
    const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    while (stack.length > 0) {
        const [y, x] = stack.pop();
        // An O on one of its four sides with no mark yet can reach the edge through this cell.
        for (const [dy, dx] of steps) {
            const ny = y + dy, nx = x + dx;
            if (ny >= 0 && ny < m && nx >= 0 && nx < n && board[ny][nx] === "O") {
                board[ny][nx] = "#";
                stack.push([ny, nx]);
            }
        }
    }
    // Unmarked O cells are enclosed; marked ones can reach the edge and go back to O.
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (board[r][c] === "O") {
                board[r][c] = "X";
            } else if (board[r][c] === "#") {
                board[r][c] = "O";
            }
        }
    }
}
