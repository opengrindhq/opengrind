/**
 * @param {number} n
 * @param {number} r
 * @param {number} p
 * @return {number}
 */
function binomialMod(n, r, p) {
    let row = [1];
    for (let items = 1; items <= n; items++) {
        const above = row;
        row = new Array(items + 1).fill(1);
        for (let j = 1; j < items; j++) {
            // Leave the newest item and choose j, or take it and choose j - 1.
            row[j] = (above[j] + above[j - 1]) % p;
        }
    }
    return row[r];
}
