/**
 * @param {string} s
 * @return {string}
 */
function lastSubstring(s) {
    const n = s.length;
    let best = "";
    for (let start = 0; start < n; start++) {
        for (let end = start + 1; end <= n; end++) {
            const piece = s.slice(start, end);
            if (piece > best) best = piece;
        }
    }
    return best;
}
