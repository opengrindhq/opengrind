/**
 * @param {string} s
 * @return {number}
 */
function numberOfSubstrings(s) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let zeros = 0;
        let ones = 0;
        for (let end = start; end < n; end++) {
            if (s[end] === '0') zeros++;
            else ones++;
            const need = zeros * zeros;
            if (ones >= need) total++;
        }
    }
    return total;
}
