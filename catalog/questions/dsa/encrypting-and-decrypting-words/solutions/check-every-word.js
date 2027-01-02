class Encrypter {
    /**
     * @param {string[]} keys
     * @param {string[]} values
     * @param {string[]} dictionary
     */
    constructor(keys, values, dictionary) {
        this.codeOf = new Map();
        keys.forEach((k, i) => this.codeOf.set(k, values[i]));
        this.dictionary = dictionary;
    }

    /**
     * @param {string} word1
     * @return {string}
     */
    encrypt(word1) {
        let out = "";
        for (const ch of word1) {
            if (!this.codeOf.has(ch)) return "";
            out += this.codeOf.get(ch);
        }
        return out;
    }

    /**
     * @param {string} word2
     * @return {number}
     */
    decrypt(word2) {
        let count = 0;
        for (const word of this.dictionary) {
            // The code is empty when a letter of the word is not a key, so it never equals word2.
            const code = this.encrypt(word);
            if (code === word2) count++;
        }
        return count;
    }
}
