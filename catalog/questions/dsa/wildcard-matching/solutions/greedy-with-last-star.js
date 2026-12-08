/**
 * @param {string} s
 * @param {string} p
 * @return {boolean}
 */
function isMatch(s, p) {
    const n = s.length, m = p.length;
    let i = 0, j = 0, starJ = -1, starI = 0;
    while (i < n) {
        if (j < m && (p[j] === '?' || p[j] === s[i])) {
            i++;
            j++;
        } else if (j < m && p[j] === '*') {
            starJ = j;
            starI = i;
            j++;
        } else if (starJ !== -1) {
            j = starJ + 1;
            starI++;
            i = starI;
        } else {
            return false;
        }
    }
    while (j < m && p[j] === '*') {
        j++;
    }
    return j === m;
}
