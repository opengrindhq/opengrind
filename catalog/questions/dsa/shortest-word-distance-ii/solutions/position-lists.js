class WordDistance {
    /**
     * @param {string[]} words
     */
    constructor(words) {
        this.positions = new Map();
        words.forEach((word, i) => {
            if (!this.positions.has(word)) this.positions.set(word, []);
            this.positions.get(word).push(i);
        });
    }

    /**
     * @param {string} word1
     * @param {string} word2
     * @return {number}
     */
    shortest(word1, word2) {
        const places1 = this.positions.get(word1), places2 = this.positions.get(word2);
        let best = Infinity, i = 0, j = 0;
        while (i < places1.length && j < places2.length) {
            const place1 = places1[i], place2 = places2[j];
            const gap = Math.abs(place1 - place2);
            best = Math.min(best, gap);
            // The earlier place is finished: later places of the other word are only farther from it.
            if (place1 < place2) i++; else j++;
        }
        return best;
    }
}
