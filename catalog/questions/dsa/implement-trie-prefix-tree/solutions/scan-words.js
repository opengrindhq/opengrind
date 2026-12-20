class Trie {
    constructor() {
        this.words = [];
    }

    /**
     * @param {string} word
     * @return {void}
     */
    insert(word) {
        this.words.push(word);
    }

    /**
     * @param {string} word
     * @return {boolean}
     */
    search(word) {
        for (let i = 0; i < this.words.length; i++) {
            const w = this.words[i];
            if (w === word) return true;
        }
        return false;
    }

    /**
     * @param {string} prefix
     * @return {boolean}
     */
    startsWith(prefix) {
        for (let i = 0; i < this.words.length; i++) {
            const w = this.words[i];
            if (w.startsWith(prefix)) return true;
        }
        return false;
    }
}
