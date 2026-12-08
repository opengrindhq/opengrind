function checkAlmostEquivalent(word1, word2) {
    const counts = new Array(26).fill(0);
    for (const ch of word1) counts[ch.charCodeAt(0) - 97]++;
    for (const ch of word2) counts[ch.charCodeAt(0) - 97]--;
    return counts.every(c => Math.abs(c) <= 3);
}
