/**
 * @param {number[][]} mat
 * @param {number} startRow
 * @param {number} startCol
 * @param {number} moves
 * @return {number[]}
 */
function simulateAnt(mat, startRow, startCol, moves) {
    const n = mat.length;
    const grid = mat.map((r) => r.slice());
    // Facing 0 is east; each right turn adds one, so 1 is south, 2 west, 3 north.
    const dr = [0, 1, 0, -1];
    const dc = [1, 0, -1, 0];
    let row = startRow, col = startCol, facing = 0;
    for (let step = 0; step < moves; step++) {
        if (grid[row][col] === 1) facing = (facing + 1) % 4;
        else facing = (facing + 3) % 4;
        grid[row][col] ^= 1;
        row += dr[facing];
        col += dc[facing];
        if (row < 0 || row >= n || col < 0 || col >= n) return [-1, -1];
    }
    return [row, col];
}
