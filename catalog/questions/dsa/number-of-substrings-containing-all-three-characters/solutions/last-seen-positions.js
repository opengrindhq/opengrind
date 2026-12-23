/**
 * @param {string} s
 * @return {number}
 */
function numberOfSubstrings(s) {
    const last = [-1, -1, -1];
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        last[ch.charCodeAt(0) - 97] = i;
        const earliest = Math.min(last[0], last[1], last[2]);
        if (earliest >= 0) {
            const starts = earliest + 1;
            total += starts;
        }
    }
    return total;
}
