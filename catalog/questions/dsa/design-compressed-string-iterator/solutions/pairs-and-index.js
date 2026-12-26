class StringIterator {
    /**
     * @param {string} compressedString
     */
    constructor(compressedString) {
        this.letters = [];  // the letter of each run
        this.left = [];     // copies left in each run
        this.index = 0;     // the current run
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

    passUsedUp() {
        while (this.index < this.left.length && this.left[this.index] === 0) this.index++;
    }

    /**
     * @return {string}
     */
    next() {
        this.passUsedUp();
        if (this.index === this.letters.length) return ' ';
        this.left[this.index]--;
        return this.letters[this.index];
    }

    /**
     * @return {boolean}
     */
    hasNext() {
        this.passUsedUp();
        return this.index < this.letters.length;
    }
}
