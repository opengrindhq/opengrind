class WordFilter {
    /**
     * @param {string[]} words
     */
    constructor(words) {
        this.best = new Map();
        words.forEach((w, i) => {
            const n = w.length;
            for (let a = 1; a <= n; a++) {
                for (let b = 1; b <= n; b++) {
                    // Words come in index order, so the latest store for a key keeps the largest index.
                    this.best.set(w.slice(0, a) + "#" + w.slice(n - b), i);
                }
            }
        });
    }

    /**
     * @param {string} pref
     * @param {string} suff
     * @return {number}
     */
    f(pref, suff) {
        const v = this.best.get(pref + "#" + suff);
        return v === undefined ? -1 : v;
    }
}
