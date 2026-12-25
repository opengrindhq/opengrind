class WordFilter {
    /**
     * @param {string[]} words
     */
    constructor(words) {
        this.words = words;
    }

    /**
     * @param {string} pref
     * @param {string} suff
     * @return {number}
     */
    f(pref, suff) {
        let best = -1;
        for (let i = 0; i < this.words.length; i++) {
            const w = this.words[i];
            const starts = w.startsWith(pref);
            const ends = w.endsWith(suff);
            if (starts && ends) {
                best = i; // words come in index order, so a later fit is a larger index
            }
        }
        return best;
    }
}
