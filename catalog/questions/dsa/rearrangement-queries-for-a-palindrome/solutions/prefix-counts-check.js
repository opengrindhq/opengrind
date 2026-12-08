/**
 * @param {string} s
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function canMakePalindromeQueries(s, queries) {
    const n = s.length, half = n >> 1;
    // left[k][c]: count of letter c in s[0..k-1]; right[k][c]: count of c among their mirror partners.
    const left = [new Array(26).fill(0)];
    const right = [new Array(26).fill(0)];
    const bad = [0];
    for (let i = 0; i < half; i++) {
        const partner = s[n - 1 - i];
        const nextLeft = left[i].slice();
        const nextRight = right[i].slice();
        nextLeft[s.charCodeAt(i) - 97]++;
        nextRight[partner.charCodeAt(0) - 97]++;
        left.push(nextLeft);
        right.push(nextRight);
        bad.push(bad[i] + (s[i] !== partner ? 1 : 0));
    }
    const inRange = (pre, lo, hi, ch) => (lo < hi ? pre[hi][ch] - pre[lo][ch] : 0);
    const badIn = (lo, hi) => (lo < hi ? bad[hi] - bad[lo] : 0);

    return queries.map(([a, b, c, d]) => {
        const aLo = a, aHi = b + 1;
        const bLo = n - 1 - d, bHi = n - c;
        const xLo = Math.max(aLo, bLo), xHi = Math.min(aHi, bHi);
        const touched = badIn(aLo, aHi) + badIn(bLo, bHi) - badIn(xLo, xHi);
        if (touched !== bad[half]) {
            return false;
        }
        for (let ch = 0; ch < 26; ch++) {
            const needA = inRange(left, aLo, aHi, ch) - inRange(right, aLo, aHi, ch) + inRange(right, xLo, xHi, ch);
            const needB = inRange(right, bLo, bHi, ch) - inRange(left, bLo, bHi, ch) + inRange(left, xLo, xHi, ch);
            if (needA !== needB || needA < 0) {
                return false;
            }
        }
        return true;
    });
}
