/**
 * @param {string[]} words
 * @return {number}
 */
function similarPairs(words) {
    const seen = new Map();
    let pairs = 0;
    for (const w of words) {
        let mask = 0;
        for (const c of w) {
            mask |= 1 << (c.charCodeAt(0) - 97);
        }
        const before = seen.get(mask) || 0;
        pairs += before;
        seen.set(mask, before + 1);
    }
    return pairs;
}
