class StreamChecker {
    /**
     * @param {string[]} words
     */
    constructor(words) {
        this.words = words;
        this.stream = "";
    }

    /**
     * @param {character} letter
     * @return {boolean}
     */
    query(letter) {
        this.stream += letter;
        // Try every word against the end of the whole stream.
        for (let i = 0; i < this.words.length; i++) {
            const word = this.words[i];
            if (word.length > this.stream.length) continue; // not enough letters have arrived for this word
            const start = this.stream.length - word.length;
            if (this.stream.startsWith(word, start)) return true;
        }
        return false;
    }
}
