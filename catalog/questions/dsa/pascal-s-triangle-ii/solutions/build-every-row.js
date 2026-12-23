/**
 * @param {number} rowIndex
 * @return {number[]}
 */
function getRow(rowIndex) {
    const rows = [[1]];
    for (let i = 1; i <= rowIndex; i++) {
        const above = rows[i - 1];
        const row = [1];
        rows.push(row);
        for (let j = 1; j < i; j++) {
            const left = above[j - 1];
            const right = above[j];
            const entry = left + right;
            row.push(entry);
        }
        row.push(1);
    }
    return rows[rowIndex];
}
