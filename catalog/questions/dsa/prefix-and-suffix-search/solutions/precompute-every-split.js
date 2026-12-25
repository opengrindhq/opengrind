class WordFilter {
    /**
     * @param {string[]} words
     */
    constructor(words) {
        this.best = new Map();
        words.forEach((w, i) => {
            const n = w.length;
            for (let a = 1; a <= n; a++) {
                const prefix = w.slice(0, a);
                for (let b = 1; b <= n; b++) {
                    const suffix = w.slice(n - b);
                    // Words come in index order, so the latest store for a key keeps the largest index.
                    this.best.set(prefix + "#" + suffix, i);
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
