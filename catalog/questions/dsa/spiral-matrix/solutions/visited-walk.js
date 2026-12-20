/**
 * @param {number[][]} matrix
 * @return {number[]}
 */
function spiralOrder(matrix) {
    const rows = matrix.length, cols = matrix[0].length;
    const cells = rows * cols;
    const seen = Array.from({ length: rows }, () => new Array(cols).fill(false));
    // Right, down, left, up: each turn moves to the next direction, clockwise.
    const dirs = [[0, 1], [1, 0], [0, -1], [-1, 0]];
    let r = 0, c = 0, d = 0;
    const out = [];
    for (let k = 0; k < cells; k++) {
        out.push(matrix[r][c]);
        seen[r][c] = true;
        let nr = r + dirs[d][0], nc = c + dirs[d][1];
        // Turn when the next cell is off the grid or already taken.
        if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || seen[nr][nc]) {
            d = (d + 1) % 4;
            nr = r + dirs[d][0];
            nc = c + dirs[d][1];
        }
        r = nr;
        c = nc;
    }
    return out;
}
