/**
 * @param {string} s
 * @return {number}
 */
function findTheLongestBalancedSubstring(s) {
    const chars = [];
    const lengths = [];
    for (const ch of s) {
        const last = chars.length - 1;
        if (last >= 0 && chars[last] === ch) {
            lengths[last]++;
        } else {
            chars.push(ch);
            lengths.push(1);
        }
    }
    let best = 0;
    for (let i = 0; i + 1 < chars.length; i++) {
        if (chars[i] === '0' && chars[i + 1] === '1') {
            best = Math.max(best, 2 * Math.min(lengths[i], lengths[i + 1]));
        }
    }
    return best;
}
