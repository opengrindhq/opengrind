/**
 * @param {number} n
 * @return {number}
 */
function integerBreak(n) {
    // best[m] is the largest product when m is cut at least once. A 1 can't be cut, so best[1] stays 0.
    const best = new Array(n + 1).fill(0);
    for (let m = 2; m <= n; m++) {
        const products = [];
        for (let first = 1; first < m; first++) {
            const rest = m - first;
            const restMost = Math.max(rest, best[rest]);  // keep the rest whole, or cut it at its best
            products.push(first * restMost);
        }
        best[m] = Math.max(...products);
    }
    return best[n];
}
