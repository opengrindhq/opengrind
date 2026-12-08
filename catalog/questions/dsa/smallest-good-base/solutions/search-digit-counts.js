/**
 * @param {string} n
 * @return {string}
 */
function smallestGoodBase(n) {
    // Digits are BigInt so that values near 10^18 stay exact.
    const limit = BigInt(n);
    // The sum 1 + base + base^2 + ... with `digits` terms. It stops at limit + 1n once it passes limit.
    const digitSum = (base, digits) => {
        let total = 0n, power = 1n;
        for (let i = 0; i < digits; i++) {
            total += power;
            if (total > limit) return limit + 1n;
            if (i + 1 < digits) {
                if (power > limit / base) return limit + 1n;
                power *= base;
            }
        }
        return total;
    };
    // More ones means a smaller base, so try the largest count first.
    for (let digits = 62; digits >= 2; digits--) {
        let lo = 2n, hi = limit - 1n;
        while (lo <= hi) {
            const mid = (lo + hi) / 2n;
            const total = digitSum(mid, digits);
            if (total === limit) return mid.toString();
            if (total < limit) lo = mid + 1n;
            else hi = mid - 1n;
        }
    }
    return (limit - 1n).toString();
}
