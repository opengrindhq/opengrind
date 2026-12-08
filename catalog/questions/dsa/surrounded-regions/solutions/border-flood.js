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
        const [r, c] = stack.pop();
        for (const [dr, dc] of steps) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && board[nr][nc] === "O") {
                board[nr][nc] = "#";
                stack.push([nr, nc]);
            }
        }
    }
    // Unmarked O cells are enclosed; marked ones touch the edge and go back to O.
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
