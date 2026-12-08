/**
 * @param {string} s
 * @param {number} numRows
 * @return {string}
 */
function convert(s, numRows) {
    if (numRows === 1) {
        return s;
    }
    const rows = Array.from({ length: numRows }, () => []);
    let row = 0, step = 1;
    for (const ch of s) {
        rows[row].push(ch);
        // Turn around at the top and at the bottom.
        if (row === 0) {
            step = 1;
        } else if (row === numRows - 1) {
            step = -1;
        }
        row += step;
    }
    return rows.map((r) => r.join("")).join("");
}
