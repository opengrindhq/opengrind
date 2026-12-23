/**
 * @param {string} s
 * @return {number}
 */
function minCut(s) {
    const n = s.length;

    // Fewest palindromes that s from `start` on can be cut into, trying every one that could come first.
    function pieces(start) {
        if (start === n) {
            return 0;
        }
        let best = n;
        for (let end = start + 1; end <= n; end++) {
            const piece = s.slice(start, end);
            if (piece === [...piece].reverse().join("")) {
                const rest = pieces(end);
                const count = 1 + rest;
                best = Math.min(best, count);
            }
        }
        return best;
    }

    const cuts = pieces(0) - 1;  // a cut falls between two pieces, so there is one fewer
    return cuts;
}
