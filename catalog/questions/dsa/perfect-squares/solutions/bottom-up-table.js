/**
 * @param {number} n
 * @return {number}
 */
function numSquares(n) {
    const squares = [];
    for (let k = 1; k * k <= n; k++) squares.push(k * k);
    const best = new Array(n + 1).fill(0);
    for (let total = 1; total <= n; total++) {
        let fewest = total;  // all ones always works
        for (const s of squares) {
            if (s > total) break;
            fewest = Math.min(fewest, best[total - s] + 1);
        }
        best[total] = fewest;
    }
    return best[n];
}
