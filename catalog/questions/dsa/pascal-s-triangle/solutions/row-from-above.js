/**
 * @param {number} numRows
 * @return {number[][]}
 */
function generate(numRows) {
    const rows = [];
    for (let i = 0; i < numRows; i++) {
        const row = new Array(i + 1).fill(1);  // both ends are 1; the middle is written below
        for (let j = 1; j < i; j++) {
            const aboveLeft = rows[i - 1][j - 1];
            const above = rows[i - 1][j];
            row[j] = aboveLeft + above;
        }
        rows.push(row);
    }
    return rows;
}
