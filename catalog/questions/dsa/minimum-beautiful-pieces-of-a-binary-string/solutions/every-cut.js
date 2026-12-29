/**
 * @param {string} s
 * @return {number}
 */
function minimumBeautifulSubstrings(s) {
    const n = s.length;
    const unreachable = n + 1;  // more pieces than any cut can have

    // Fewest beautiful pieces for s from `start` on, trying every one that could come first.
    function fewestFrom(start) {
        if (start === n) return 0;
        let best = unreachable;
        for (let end = start + 1; end <= n; end++) {
            const piece = s.slice(start, end);
            if (isBeautiful(piece)) {
                const rest = fewestFrom(end);
                const count = rest + 1;
                best = Math.min(best, count);
            }
        }
        return best;
    }

    const answer = fewestFrom(0);
    return answer < unreachable ? answer : -1;
}

function isBeautiful(piece) {
    if (piece[0] !== '1') return false;
    let value = parseInt(piece, 2);
    while (value % 5 === 0) value /= 5;
    return value === 1;
}
