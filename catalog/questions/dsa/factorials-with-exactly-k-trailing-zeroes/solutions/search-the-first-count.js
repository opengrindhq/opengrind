/**
 * @param {number} k
 * @return {number}
 */
function preimageSizeFZF(k) {
    const zeroes = (x) => {
        let total = 0;
        while (x > 0) {
            x = Math.floor(x / 5);
            total += x;
        }
        return total;
    };
    let lo = 0, hi = 5 * k;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (zeroes(mid) < k) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return zeroes(lo) === k ? 5 : 0;
}
