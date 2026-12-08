/**
 * @param {string} s
 * @return {number}
 */
function maxDepth(s) {
    let depth = 0, best = 0;
    for (const ch of s) {
        if (ch === "(") {
            depth++;
            best = Math.max(best, depth);
        } else if (ch === ")") {
            depth--;
        }
    }
    return best;
}
