/**
 * @param {number} n
 * @return {number}
 */
function numSquares(n) {
    // Fewest squares that add up to exactly `rest`.
    function fewest(rest) {
        if (rest === 0) {
            return 0;
        }
        let best = rest;  // all ones always works
        for (let k = Math.floor(Math.sqrt(rest)); k > 0; k--) {
            const square = k * k;
            const left = rest - square;
            const after = fewest(left);  // squares still needed after this one
            const count = after + 1;
            best = Math.min(best, count);
        }
        return best;
    }
    const result = fewest(n);
    return result;
}
