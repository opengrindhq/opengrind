/**
 * @param {string} s
 * @param {string} p
 * @return {boolean}
 */
function isMatch(s, p) {
    const n = s.length, m = p.length;
    let i = 0, j = 0, starJ = -1, starI = 0;
    while (i < n) {
        const letter = s[i];
        // Nothing is wanted once the pattern has run out, so the text left over counts as a mismatch.
        const want = j < m ? p[j] : '';
        if (want === '?' || want === letter) {
            i++;
            j++;
        } else if (want === '*') {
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
