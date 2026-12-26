/**
 * @param {string} s
 * @return {boolean}
 */
function isSortable(s) {
    const n = s.length;
    // cleanLeft[p]: no two 0s left of cut p are neighbours.
    const cleanLeft = new Array(n + 1).fill(true);
    const cleanRight = new Array(n + 1).fill(true);
    for (let p = 2; p <= n; p++) {
        cleanLeft[p] = cleanLeft[p - 1] && !(s[p - 2] === '0' && s[p - 1] === '0');
    }
    // cleanRight[p]: no two 1s right of cut p are neighbours.
    for (let p = n - 2; p >= 0; p--) {
        cleanRight[p] = cleanRight[p + 1] && !(s[p] === '1' && s[p + 1] === '1');
    }
    for (let p = 0; p <= n; p++) {
        const zeroThenOne = p > 0 && p < n && s[p - 1] === '0' && s[p] === '1';
        if (zeroThenOne) continue;
        if (cleanLeft[p] && cleanRight[p]) return true;
    }
    return false;
}
