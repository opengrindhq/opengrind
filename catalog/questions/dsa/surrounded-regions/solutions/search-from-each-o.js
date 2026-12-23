/**
 * @param {character[][]} board
 * @return {void}
 */
function solve(board) {
    const m = board.length, n = board[0].length;
    const cells = [];
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (board[r][c] === "O") cells.push([r, c]);
        }
    }
    const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    for (const [r, c] of cells) {
        if (board[r][c] !== "O") continue; // Captured already, with an earlier cell of its region.
        // Search the region of this cell. Reaching the edge means it is not enclosed.
        // A cell is kept as one number, row * n + column.
        const seen = new Set([r * n + c]);
        const stack = [[r, c]];
        let touchesEdge = false;
        while (stack.length > 0) {
            const [y, x] = stack.pop();
            if (y === 0 || y === m - 1 || x === 0 || x === n - 1) {
                touchesEdge = true;
                break;
            }
            for (const [dy, dx] of steps) {
                const ny = y + dy, nx = x + dx;
                if (board[ny][nx] === "O" && !seen.has(ny * n + nx)) {
                    seen.add(ny * n + nx);
                    stack.push([ny, nx]);
                }
            }
        }
        if (!touchesEdge) {
            for (const key of seen) board[Math.floor(key / n)][key % n] = "X";
        }
    }
}
