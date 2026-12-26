/**
 * @param {string[]} words
 * @return {string}
 */
function secondMostFrequent(words) {
    const counts = new Map();
    for (const word of words) counts.set(word, (counts.get(word) || 0) + 1);
    if (counts.size < 2) return "";
    // The distinct words, highest count first.
    const ranked = [...counts.keys()].sort((a, b) => counts.get(b) - counts.get(a));
    return ranked[1];
}
