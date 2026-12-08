/**
 * @param {string[]} words
 * @return {string}
 */
function secondMostFrequent(words) {
    const counts = new Map();
    for (const w of words) counts.set(w, (counts.get(w) || 0) + 1);
    if (counts.size < 2) return "";
    const ranked = [...counts.keys()].sort((a, b) => counts.get(b) - counts.get(a));
    return ranked[1];
}
