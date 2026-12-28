/**
 * @param {string} s
 * @param {string} chars
 * @param {number[]} vals
 * @return {number}
 */
function highestSubstringCost(s, chars, vals) {
    const custom = new Map();
    for (let i = 0; i < chars.length; i++) {
        custom.set(chars[i], vals[i]);
    }
    let running = 0, best = 0;
    for (const ch of s) {
        const cost = custom.has(ch) ? custom.get(ch) : ch.charCodeAt(0) - 96;
        // A negative running cost would only lower the next piece, so start fresh from zero instead.
        const carried = Math.max(running, 0);
        running = carried + cost;
        best = Math.max(best, running);
    }
    return best;
}
