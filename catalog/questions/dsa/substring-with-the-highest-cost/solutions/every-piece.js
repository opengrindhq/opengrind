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
    let best = 0;  // the empty piece
    for (let start = 0; start < s.length; start++) {
        let total = 0;
        for (let end = start; end < s.length; end++) {
            const ch = s[end];
            const cost = custom.has(ch) ? custom.get(ch) : ch.charCodeAt(0) - 96;
            total += cost;  // the piece from start to end
            best = Math.max(best, total);
        }
    }
    return best;
}
