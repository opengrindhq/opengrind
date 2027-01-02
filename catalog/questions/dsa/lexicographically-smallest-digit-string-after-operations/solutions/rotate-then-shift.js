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
    for (let turn = 0; turn < n; turn += step) {
        const rotated = s.slice(n - turn) + s.slice(0, n - turn);
        for (let evenAdd = 0; evenAdd < 10; evenAdd += unit) {
            // Only an odd rotation can move a digit from an even position to an odd one.
            if (b % 2 === 0 && evenAdd !== 0) continue;
            for (let oddAdd = 0; oddAdd < 10; oddAdd += unit) {
                let cand = '';
                for (let i = 0; i < n; i++) {
                    const shift = i % 2 === 0 ? evenAdd : oddAdd;
                    cand += ((rotated.charCodeAt(i) - 48 + shift) % 10).toString();
                }
                if (best === null || cand < best) best = cand;
            }
        }
    }
    return best;
}
