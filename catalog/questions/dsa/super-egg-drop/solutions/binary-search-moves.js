/**
 * @param {number} k
 * @param {number} n
 * @return {number}
 */
function superEggDrop(k, n) {
    let lo = 1, hi = n;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        // Floors settled with mid drops: the sum of C(mid, i) for i from 1 to k.
        let floors = 0, ways = 1;
        for (let i = 1; i <= Math.min(k, mid); i++) {
            ways = ways * (mid - i + 1) / i; // C(mid, i): which i of the drops break an egg
            floors += ways;
            if (floors >= n) break;
        }
        if (floors >= n) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
