/**
 * @param {string[][]} boxGrid
 * @return {string[][]}
 */
function rotateTheBox(boxGrid) {
    const m = boxGrid.length, n = boxGrid[0].length;
    const result = Array.from({ length: n }, () => Array(m).fill("."));
    for (let r = 0; r < m; r++) {
        // Row r of the crate becomes this column of the result.
        const column = m - 1 - r;
        // The lowest spot the next stone in this row can reach, counting from the floor end.
        let freeSpot = n - 1;
        for (let c = n - 1; c >= 0; c--) {
            const cell = boxGrid[r][c];
            if (cell === "*") {
                result[c][column] = "*";
                freeSpot = c - 1;
            } else if (cell === "#") {
                result[freeSpot][column] = "#";
                freeSpot--;
            }
        }
    }
    return result;
}
