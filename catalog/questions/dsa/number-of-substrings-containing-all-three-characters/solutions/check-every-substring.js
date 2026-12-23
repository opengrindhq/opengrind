/**
 * @param {string} s
 * @return {number}
 */
function numberOfSubstrings(s) {
    let total = 0;
    const n = s.length;
    for (let start = 0; start < n; start++) {
        const seen = new Set();
        let found = 0;
        for (let end = start; end < n; end++) {
            seen.add(s[end]);
            if (seen.size === 3) {
                found++;
            }
        }
        total += found;
    }
    return total;
}
