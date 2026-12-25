function countWords(words1, words2) {
    const count1 = new Map();
    const count2 = new Map();
    for (const w of words1) {
        count1.set(w, (count1.get(w) || 0) + 1);
    }
    for (const w of words2) {
        count2.set(w, (count2.get(w) || 0) + 1);
    }
    let total = 0;
    for (const [word, c] of count1) {
        if (c === 1 && count2.get(word) === 1) {
            total++;
        }
    }
    return total;
}
