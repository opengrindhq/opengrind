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
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const left = masks[i];
            const right = masks[j];
            const both = left & right;
            if (both === 0) {
                const score = words[i].length * words[j].length;
                best = Math.max(best, score);
            }
        }
    }
    return best;
}
