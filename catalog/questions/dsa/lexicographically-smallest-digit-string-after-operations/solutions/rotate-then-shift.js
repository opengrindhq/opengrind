/**
 * @param {string} s
 * @param {number} a
 * @param {number} b
 * @return {string}
 */
function findLexSmallestString(s, a, b) {
    const n = s.length;
    const gcd = (x, y) => (y === 0 ? x : gcd(y, x % y));
    const step = gcd(b, n);
    const unit = gcd(a, 10);
    let best = null;
    for (let r = 0; r < n; r += step) {
        const rotated = s.slice(n - r) + s.slice(0, n - r);
        for (let c0 = 0; c0 < 10; c0 += unit) {
            // Only an odd rotation can move a digit from an even position to an odd one.
            if (b % 2 === 0 && c0 !== 0) continue;
            for (let c1 = 0; c1 < 10; c1 += unit) {
                let cand = '';
                for (let i = 0; i < n; i++) {
                    const shift = i % 2 === 0 ? c0 : c1;
                    cand += ((rotated.charCodeAt(i) - 48 + shift) % 10).toString();
                }
                if (best === null || cand < best) best = cand;
            }
        }
    }
    return best;
}
