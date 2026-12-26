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
     * @return {number}
     */
    countWordsEqualTo(word) {
        let matches = 0;
        for (const stored of this.words) {
            if (stored === word) matches++;
        }
        return matches;
    }

    /**
     * @param {string} prefix
     * @return {number}
     */
    countWordsStartingWith(prefix) {
        let matches = 0;
        for (const stored of this.words) {
            if (stored.startsWith(prefix)) matches++;
        }
        return matches;
    }

    /**
     * @param {string} word
     * @return {void}
     */
    erase(word) {
        this.words.splice(this.words.indexOf(word), 1); // takes out one copy only
    }
}
