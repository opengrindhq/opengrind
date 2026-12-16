/**
 * @param {string} s
 * @param {string} t
 * @return {string}
 */
function minWindow(s, t) {
    let bestStart = 0, bestLen = Infinity;
    for (let start = 0; start < s.length; start++) {
        const need = new Map(); // above zero: copies this piece still lacks
        for (const ch of t) {
            need.set(ch, (need.get(ch) || 0) + 1);
        }
        let missing = t.length;
        for (let end = start; end < s.length; end++) {
            const ch = s[end];
            if ((need.get(ch) || 0) > 0) {
                missing--;
            }
            need.set(ch, (need.get(ch) || 0) - 1);
            if (missing === 0) {
                // The first complete end is the shortest piece for this start.
                const length = end - start + 1;
                if (length < bestLen) {
                    bestStart = start;
                    bestLen = length;
                }
                break;
            }
        }
    }
    return bestLen === Infinity ? "" : s.substring(bestStart, bestStart + bestLen);
}
