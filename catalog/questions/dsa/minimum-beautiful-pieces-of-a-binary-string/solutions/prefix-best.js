/**
 * @param {string} s
 * @return {number}
 */
function minimumBeautifulSubstrings(s) {
    const n = s.length;
    const unreachable = n + 1;  // more pieces than any cut can have
    // best[i] is the fewest beautiful pieces that cover the first i digits.
    const best = new Array(n + 1).fill(unreachable);
    best[0] = 0;
    for (let end = 1; end <= n; end++) {
        for (let start = 0; start < end; start++) {
            if (best[start] < unreachable && isBeautiful(s.slice(start, end))) {
                const count = best[start] + 1;
                best[end] = Math.min(best[end], count);
            }
        }
    }
    return best[n] < unreachable ? best[n] : -1;
}

function isBeautiful(piece) {
    if (piece[0] !== '1') return false;
    let value = parseInt(piece, 2);
    while (value % 5 === 0) value /= 5;
    return value === 1;
}
