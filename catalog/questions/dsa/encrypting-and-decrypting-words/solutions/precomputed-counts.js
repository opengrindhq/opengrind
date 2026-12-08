class Encrypter {
    /**
     * @param {string[]} keys
     * @param {string[]} values
     * @param {string[]} dictionary
     */
    constructor(keys, values, dictionary) {
        // The code for each key, and how many dictionary words encrypt to each code.
        this.codeOf = new Map();
        keys.forEach((k, i) => this.codeOf.set(k, values[i]));
        this.counts = new Map();
        for (const word of dictionary) {
            const code = this.encryptWord(word);
            if (code !== "") this.counts.set(code, (this.counts.get(code) || 0) + 1);
        }
    }

    encryptWord(word) {
        let out = "";
        for (const ch of word) {
            if (!this.codeOf.has(ch)) return "";
            out += this.codeOf.get(ch);
        }
        return out;
    }

    /**
     * @param {string} word1
     * @return {string}
     */
    encrypt(word1) {
        return this.encryptWord(word1);
    }

    /**
     * @param {string} word2
     * @return {number}
     */
    decrypt(word2) {
        return this.counts.get(word2) || 0;
    }
}
