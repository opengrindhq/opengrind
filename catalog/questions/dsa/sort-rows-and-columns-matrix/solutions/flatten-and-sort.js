/**
 * @param {number[][]} mat
 * @return {number[]}
 */
function sortMatrix(mat) {
    const values = [];
    for (const row of mat) {
        for (const value of row) {
            values.push(value);
        }
    }
    values.sort((a, b) => a - b);  // without the comparison, numbers are sorted as text
    return values;
}
