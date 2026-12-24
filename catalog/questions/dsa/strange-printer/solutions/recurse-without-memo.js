/**
 * @param {string} s
 * @return {number}
 */
function strangePrinter(s) {
    // The fewest turns that leave s[i..j] on the strip.
    function solve(i, j) {
        if (i > j) return 0;
        const rest = solve(i + 1, j);
        const alone = 1 + rest;  // print s[i] in its own turn
        let best = alone;
        for (let k = i + 1; k <= j; k++) {
            if (s[k] === s[i]) {
                // The turn that prints s[k] starts early enough to print s[i] too.
                const between = solve(i + 1, k - 1);
                const onward = solve(k, j);
                const shared = between + onward;
                best = Math.min(best, shared);
            }
        }
        return best;
    }

    return solve(0, s.length - 1);
}
