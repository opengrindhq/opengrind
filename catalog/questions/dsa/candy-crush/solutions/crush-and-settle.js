/**
 * @param {number[][]} board
 * @return {number[][]}
 */
function candyCrush(board) {
    const m = board.length, n = board[0].length;
    const grid = board.map((row) => row.slice());
    while (true) {
        const marked = Array.from({length: m}, () => new Array(n).fill(false));
        let any = false;
        for (let i = 0; i < m; i++) {
            for (let j = 0; j < n; j++) {
                const v = grid[i][j];
                if (v === 0) continue;
                if (j + 2 < n && grid[i][j + 1] === v && grid[i][j + 2] === v) {
                    marked[i][j] = marked[i][j + 1] = marked[i][j + 2] = true;
                    any = true;
                }
                if (i + 2 < m && grid[i + 1][j] === v && grid[i + 2][j] === v) {
                    marked[i][j] = marked[i + 1][j] = marked[i + 2][j] = true;
                    any = true;
                }
            }
        }
        if (!any) return grid;
        for (let i = 0; i < m; i++) {
            for (let j = 0; j < n; j++) {
                if (marked[i][j]) grid[i][j] = 0;
            }
        }
        // Pack each column's candies to the bottom, reading from the bottom up.
        for (let j = 0; j < n; j++) {
            let write = m - 1;
            for (let i = m - 1; i >= 0; i--) {
                if (grid[i][j] !== 0) {
                    grid[write][j] = grid[i][j];
                    write--;
                }
            }
            for (let i = write; i >= 0; i--) grid[i][j] = 0;
        }
    }
}
