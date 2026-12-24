class WordDistance {
    /**
     * @param {string[]} words
     */
    constructor(words) {
        this.words = words;
    }

    /**
     * @param {string} word1
     * @param {string} word2
     * @return {number}
     */
    shortest(word1, word2) {
        // Reads the whole list again on every question.
        let best = this.words.length, last1 = -1, last2 = -1;
        for (let i = 0; i < this.words.length; i++) {
            const word = this.words[i];
            if (word === word1) {
                last1 = i;
                if (last2 !== -1) {
                    const gap = i - last2;
                    best = Math.min(best, gap);
                }
            } else if (word === word2) {
                last2 = i;
                if (last1 !== -1) {
                    const gap = i - last1;
                    best = Math.min(best, gap);
                }
            }
        }
        return best;
    }
}
