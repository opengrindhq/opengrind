/**
 * @param {string[]} words
 * @param {number} k
 * @return {string[]}
 */
function topKFrequent(words, k) {
    const counts = new Map();
    for (const w of words) counts.set(w, (counts.get(w) || 0) + 1);
    const ranked = [...counts.keys()].sort((a, b) => {
        if (counts.get(a) !== counts.get(b)) return counts.get(b) - counts.get(a);
        return a < b ? -1 : a > b ? 1 : 0;
    });
    return ranked.slice(0, k);
}
