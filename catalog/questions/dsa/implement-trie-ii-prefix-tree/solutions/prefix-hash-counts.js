class Trie {
    constructor() {
        this.equal = new Map(); // whole word -> stored copies of it
        this.prefixes = new Map(); // prefix -> stored copies that start with it
    }

    change(word, step) {
        this.equal.set(word, (this.equal.get(word) ?? 0) + step);
        for (let end = 1; end <= word.length; end++) {
            const p = word.slice(0, end);
            this.prefixes.set(p, (this.prefixes.get(p) ?? 0) + step);
        }
    }

    /**
     * @param {string} word
     * @return {void}
     */
    insert(word) {
        this.change(word, 1);
    }

    /**
     * @param {string} word
     * @return {number}
     */
    countWordsEqualTo(word) {
        return this.equal.get(word) ?? 0;
    }

    /**
     * @param {string} prefix
     * @return {number}
     */
    countWordsStartingWith(prefix) {
        return this.prefixes.get(prefix) ?? 0;
    }

    /**
     * @param {string} word
     * @return {void}
     */
    erase(word) {
        this.change(word, -1);
    }
}
