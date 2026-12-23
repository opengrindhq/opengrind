/**
 * @param {string[]} words
 * @param {number} k
 * @return {string[]}
 */
function topKFrequent(words, k) {
    const counts = new Map();
    for (const word of words) counts.set(word, (counts.get(word) || 0) + 1);
    // Higher count first, then alphabetical order.
    const ranked = [...counts.keys()].sort((a, b) => {
        if (counts.get(a) !== counts.get(b)) return counts.get(b) - counts.get(a);
        return a < b ? -1 : a > b ? 1 : 0;
    });
    const chosen = ranked.slice(0, k);
    return chosen;
}
