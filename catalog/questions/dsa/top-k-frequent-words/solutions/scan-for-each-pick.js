/**
 * @param {string[]} words
 * @param {number} k
 * @return {string[]}
 */
function topKFrequent(words, k) {
    const counts = new Map();
    for (const word of words) counts.set(word, (counts.get(word) || 0) + 1);
    const chosen = [];
    const taken = new Set();
    for (let i = 0; i < k; i++) {
        let best = null;
        for (const [word, count] of counts) {
            if (taken.has(word)) continue;
            if (best === null || count > counts.get(best) || (count === counts.get(best) && word < best)) best = word;
        }
        chosen.push(best);
        taken.add(best);
    }
    return chosen;
}
