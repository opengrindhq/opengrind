class StreamChecker {
    /**
     * @param {string[]} words
     */
    constructor(words) {
        this.words = new Set(words);
        this.longest = Math.max(...words.map((w) => w.length));
        this.recent = "";
    }

    /**
     * @param {character} letter
     * @return {boolean}
     */
    query(letter) {
        // Keep only the letters that could still be part of a word.
        this.recent = (this.recent + letter).slice(-this.longest);
        for (let length = 1; length <= this.recent.length; length++) {
            const start = this.recent.length - length;
            const ending = this.recent.slice(start);
            if (this.words.has(ending)) return true;
        }
        return false;
    }
}
