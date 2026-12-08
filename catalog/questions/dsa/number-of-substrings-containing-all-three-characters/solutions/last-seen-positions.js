/**
 * @param {string} s
 * @return {number}
 */
function numberOfSubstrings(s) {
    const last = [-1, -1, -1];
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        last[s.charCodeAt(i) - 97] = i;
        const earliest = Math.min(last[0], last[1], last[2]);
        if (earliest >= 0) {
            total += earliest + 1;
        }
    }
    return total;
}
