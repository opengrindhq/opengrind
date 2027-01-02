/**
 * @param {number} n
 * @return {string[]}
 */
function printPyramid(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        const letters = [];
        for (let k = 0; k < i; k++) letters.push(String.fromCharCode(65 + k));
        const side = n - i; // one space on each side for every row still below
        const pad = ' '.repeat(side);
        rows.push(pad + letters.join(' ') + pad);
    }
    return rows;
}
