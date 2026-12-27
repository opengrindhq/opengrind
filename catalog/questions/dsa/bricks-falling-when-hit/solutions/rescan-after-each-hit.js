/**
 * @param {number[][]} grid
 * @param {number[][]} hits
 * @return {number[]}
 */
function hitBricks(grid, hits) {
    const rows = grid.length, cols = grid[0].length;
    const board = grid.map((row) => row.slice());
    const result = [];
    const around = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    for (const [r, c] of hits) {
        if (board[r][c] === 0) {
            result.push(0);
            continue;
        }
        board[r][c] = 0;

        // Search from every brick in the top row. What the search reaches is held.
        const held = Array.from({ length: rows }, () => new Array(cols).fill(false));
        const queue = [];
        for (let col = 0; col < cols; col++) {
            if (board[0][col] === 1) {
                held[0][col] = true;
                queue.push([0, col]);
            }
        }
        for (const [x, y] of queue) { // the list grows as the search spreads
            for (const [dr, dc] of around) {
                const nx = x + dr, ny = y + dc;
                if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && board[nx][ny] === 1 && !held[nx][ny]) {
                    held[nx][ny] = true;
                    queue.push([nx, ny]);
                }
            }
        }

        // Every other brick falls, and leaves the board.
        let fallen = 0;
        for (let x = 0; x < rows; x++) {
            for (let y = 0; y < cols; y++) {
                if (board[x][y] === 1 && !held[x][y]) {
                    board[x][y] = 0;
                    fallen++;
                }
            }
        }
        result.push(fallen);
    }
    return result;
}
