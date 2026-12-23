/**
 * @param {number} rowIndex
 * @return {number[]}
 */
function getRow(rowIndex) {
    const row = new Array(rowIndex + 1).fill(1);
    for (let k = 1; k <= rowIndex; k++) {
        const before = row[k - 1];
        const choices = rowIndex - k + 1;
        const product = before * choices;
        // The division is always exact, so the entry stays an integer.
        const entry = product / k;
        row[k] = entry;
    }
    return row;
}
