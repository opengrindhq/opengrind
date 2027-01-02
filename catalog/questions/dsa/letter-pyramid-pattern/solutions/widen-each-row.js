/**
 * @param {number} n
 * @return {string[]}
 */
function printPyramid(n) {
    const width = 2 * n - 1;
    const rows = [];
    for (let i = 1; i <= n; i++) {
        const letters = [];
        for (let k = 0; k < i; k++) letters.push(String.fromCharCode(65 + k));
        rows.push(letters.join(' '));
    }
    for (let i = 1; i <= n; i++) {
        let row = rows[i - 1];
        while (row.length < width) {
            row = ' ' + row + ' '; // copies the whole row to add two spaces
            rows[i - 1] = row;
        }
    }
    return rows;
}
