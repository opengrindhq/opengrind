function checkAlmostEquivalent(word1, word2) {
    const counts = new Array(26).fill(0);
    for (const ch of word1) {
        const slot = ch.charCodeAt(0) - 97;
        counts[slot]++;
    }
    for (const ch of word2) {
        const slot = ch.charCodeAt(0) - 97;
        counts[slot]--;
    }
    return counts.every(c => Math.abs(c) <= 3);
}
