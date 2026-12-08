/**
 * @param {number[]} coins
 * @param {number} k
 * @return {number}
 */
function findKthSmallest(coins, k) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    // Each subset of coins gives its lowest common multiple, signed by inclusion-exclusion.
    const terms = [];
    for (const coin of coins) {
        const n = terms.length;
        terms.push([coin, 1]);
        for (let i = 0; i < n; i++) {
            const [t, sign] = terms[i];
            terms.push([(t / gcd(t, coin)) * coin, -sign]);
        }
    }
    const high = Math.min(...coins) * k;
    const live = terms.filter(([t]) => t <= high);
    const count = (limit) => {
        let total = 0;
        for (const [t, sign] of live) total += sign * ((limit - (limit % t)) / t);
        return total;
    };
    let low = 1, top = high;
    while (low < top) {
        const mid = Math.floor((low + top) / 2);
        if (count(mid) >= k) top = mid;
        else low = mid + 1;
    }
    return low;
}
