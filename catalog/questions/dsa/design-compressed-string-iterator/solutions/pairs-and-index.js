class StringIterator {
    /**
     * @param {string} compressedString
     */
    constructor(compressedString) {
        this.letters = [];  // the letter of each run
        this.left = [];     // copies left in each run
        this.index = 0;     // the run we are in
        let i = 0;
        const n = compressedString.length;
        while (i < n) {
            const letter = compressedString[i++];
            let count = 0;
            while (i < n && compressedString[i] >= '0' && compressedString[i] <= '9') {
                count = count * 10 + (compressedString.charCodeAt(i++) - 48);
            }
            this.letters.push(letter);
            this.left.push(count);
        }
    }

    skipEmpty() {
        while (this.index < this.left.length && this.left[this.index] === 0) this.index++;
    }

    /**
     * @return {string}
     */
    next() {
        this.skipEmpty();
        if (this.index === this.letters.length) return ' ';
        this.left[this.index]--;
        return this.letters[this.index];
    }

    /**
     * @return {boolean}
     */
    hasNext() {
        this.skipEmpty();
        return this.index < this.letters.length;
    }
}
