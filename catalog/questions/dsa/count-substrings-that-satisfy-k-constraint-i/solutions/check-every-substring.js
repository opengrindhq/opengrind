/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function countKConstraintSubstrings(s, k) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let zeros = 0, ones = 0;
        let good = 0;  // good substrings that begin at start
        for (let end = start; end < n; end++) {
            if (s[end] === '0') {
                zeros++;
            } else {
                ones++;
            }
            if (zeros <= k || ones <= k) {  // one limit is enough
                good++;
            }
        }
        total += good;
    }
    return total;
}
