function mergeAlternately(word1, word2) {
    const out = [];
    const longer = Math.max(word1.length, word2.length);
    for (let i = 0; i < longer; i++) {
        if (i < word1.length) out.push(word1[i]);
        if (i < word2.length) out.push(word2[i]);
    }
    return out.join("");
}
