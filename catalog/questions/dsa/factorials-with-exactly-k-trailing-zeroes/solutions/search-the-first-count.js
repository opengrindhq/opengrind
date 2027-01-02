/**
 * @param {number} k
 * @return {number}
 */
function preimageSizeFZF(k) {
    const trailingZeroes = (x) => {
        let total = 0;
        while (x > 0) {
            x = Math.floor(x / 5);  // multiples of 5, then of 25, then of 125
            total += x;
        }
        return total;
    };
    let lo = 0, hi = 5 * k;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const zeroes = trailingZeroes(mid);
        if (zeroes < k) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return trailingZeroes(lo) === k ? 5 : 0;
}
