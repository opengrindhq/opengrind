function sortWords(sentence) {
    const gapKey = (word) => {
        let vowels = 0;
        for (const ch of word) {
            if ("aeiou".includes(ch)) vowels++;
        }
        return Math.abs(word.length - 2 * vowels);
    };
    return sentence.split(" ").sort((a, b) => {
        const diff = gapKey(a) - gapKey(b);
        if (diff !== 0) return diff;
        return a < b ? -1 : a > b ? 1 : 0;
    });
}
