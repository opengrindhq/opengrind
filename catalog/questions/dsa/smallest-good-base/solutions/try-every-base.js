/**
 * @param {string} n
 * @return {string}
 */
function smallestGoodBase(n) {
    // BigInt, so that values near 10^18 stay exact.
    const limit = BigInt(n);
    for (let base = 2n; base < limit; base++) {
        let rest = limit, allOnes = true;
        while (rest > 0n) {
            const digit = rest % base;
            if (digit !== 1n) {
                allOnes = false;
                break;
            }
            rest /= base;
        }
        if (allOnes) return base.toString();
    }
    return (limit - 1n).toString();
}
