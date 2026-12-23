/**
 * @param {number} rowIndex
 * @return {number[]}
 */
function getRow(rowIndex) {
    const row = new Array(rowIndex + 1).fill(1);
    for (let i = 2; i <= rowIndex; i++) {
        // Right to left: the entry on the left has not changed yet, so it still holds the row above.
        for (let j = i - 1; j > 0; j--) {
            const old = row[j];
            const left = row[j - 1];
            row[j] = old + left;
        }
    }
    return row;
}
