/**
 * @param {number} n
 * @return {number}
 */
function numSquares(n) {
    const squares = [];
    for (let k = 1; k * k <= n; k++) squares.push(k * k);
    const best = new Array(n + 1).fill(0);
    for (let total = 1; total <= n; total++) {
        let smallest = total;  // the fewest squares any box we look back at needs
        for (const square of squares) {
            if (square > total) break;
            const left = total - square;
            smallest = Math.min(smallest, best[left]);
        }
        const fewest = smallest + 1;  // one more for the square taken away
        best[total] = fewest;
    }
    return best[n];
}
