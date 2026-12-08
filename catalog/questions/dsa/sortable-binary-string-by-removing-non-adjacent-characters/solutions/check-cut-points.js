/**
 * @param {string} s
 * @return {boolean}
 */
function isSortable(s) {
    const n = s.length;
    // cleanLeft[p]: the first p characters have no two side-by-side zeros.
    const cleanLeft = new Array(n + 1).fill(true);
    const cleanRight = new Array(n + 1).fill(true);
    for (let p = 2; p <= n; p++) {
        cleanLeft[p] = cleanLeft[p - 1] && !(s[p - 2] === '0' && s[p - 1] === '0');
    }
    // cleanRight[p]: the characters from index p on have no two side-by-side ones.
    for (let p = n - 2; p >= 0; p--) {
        cleanRight[p] = cleanRight[p + 1] && !(s[p] === '1' && s[p + 1] === '1');
    }
    for (let p = 0; p <= n; p++) {
        if (p > 0 && p < n && s[p - 1] === '0' && s[p] === '1') continue;
        if (cleanLeft[p] && cleanRight[p]) return true;
    }
    return false;
}
