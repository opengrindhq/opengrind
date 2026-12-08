/**
 * @param {string[]} words
 * @return {number}
 */
function maxProduct(words) {
    const n = words.length;
    const masks = words.map((word) => {
        let mask = 0;
        for (const ch of word) {
            mask |= 1 << (ch.charCodeAt(0) - 97);
        }
        return mask;
    });
    let best = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            if ((masks[i] & masks[j]) === 0) {
                best = Math.max(best, words[i].length * words[j].length);
            }
        }
    }
    return best;
}
