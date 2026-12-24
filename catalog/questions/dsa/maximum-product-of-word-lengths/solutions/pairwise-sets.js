/**
 * @param {string[]} words
 * @return {number}
 */
function maxProduct(words) {
    let best = 0;
    const n = words.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const left = new Set(words[i]);
            const right = new Set(words[j]);
            const shared = [...left].filter((ch) => right.has(ch));
            if (shared.length === 0) {
                const score = words[i].length * words[j].length;
                best = Math.max(best, score);
            }
        }
    }
    return best;
}
