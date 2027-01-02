/**
 * @param {number[]} a
 * @param {number} x
 * @return {number}
 */
function maxEqualLength(a, x) {
    let best = 0;
    for (let left = 0; left < a.length; left++) {
        let high = 0, total = 0;
        let size = 0;  // the longest run from this start that fits the budget
        for (let right = left; right < a.length; right++) {
            high = Math.max(high, a[right]);
            total += a[right];
            const cost = (right - left + 1) * high - total;
            if (cost > x) break;  // a longer run never costs less
            size = right - left + 1;
        }
        best = Math.max(best, size);
    }
    return best;
}
