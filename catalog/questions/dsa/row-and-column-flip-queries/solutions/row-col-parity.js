/**
 * @param {number} m
 * @param {number} n
 * @param {number[][]} queries
 * @return {number[]}
 */
function flipQueries(m, n, queries) {
    const rowBit = new Array(m + 1).fill(0);
    const colBit = new Array(n + 1).fill(0);
    let onesRows = 0, onesCols = 0;
    const out = [];
    for (const [kind, axis, idx] of queries) {
        if (kind === 1) {
            if (axis === 0) {
                rowBit[idx] ^= 1;
                onesRows += rowBit[idx] === 1 ? 1 : -1;
            } else {
                colBit[idx] ^= 1;
                onesCols += colBit[idx] === 1 ? 1 : -1;
            }
        } else if (axis === 0) {
            out.push(rowBit[idx] === 0 ? n - onesCols : onesCols);
        } else {
            out.push(colBit[idx] === 0 ? m - onesRows : onesRows);
        }
    }
    return out;
}
