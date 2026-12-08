class WordDistance {
    /**
     * @param {string[]} words
     */
    constructor(words) {
        this.positions = new Map();
        words.forEach((w, i) => {
            if (!this.positions.has(w)) this.positions.set(w, []);
            this.positions.get(w).push(i);
        });
    }

    /**
     * @param {string} word1
     * @param {string} word2
     * @return {number}
     */
    shortest(word1, word2) {
        const a = this.positions.get(word1), b = this.positions.get(word2);
        let best = Infinity, i = 0, j = 0;
        while (i < a.length && j < b.length) {
            best = Math.min(best, Math.abs(a[i] - b[j]));
            if (a[i] < b[j]) i++; else j++;
        }
        return best;
    }
}
