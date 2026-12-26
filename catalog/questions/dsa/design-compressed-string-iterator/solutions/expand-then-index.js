class StringIterator {
    /**
     * @param {string} compressedString
     */
    constructor(compressedString) {
        const parts = [];
        let i = 0;
        const n = compressedString.length;
        while (i < n) {
            const letter = compressedString[i++];
            let count = 0;
            while (i < n && compressedString[i] >= '0' && compressedString[i] <= '9') {
                count = count * 10 + (compressedString.charCodeAt(i++) - 48);
            }
            parts.push(letter.repeat(count));
        }
        this.text = parts.join('');
        this.pos = 0;
    }

    /**
     * @return {string}
     */
    next() {
        if (this.pos === this.text.length) return ' ';
        this.pos++;
        return this.text[this.pos - 1];
    }

    /**
     * @return {boolean}
     */
    hasNext() {
        return this.pos < this.text.length;
    }
}
