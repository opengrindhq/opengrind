class RLEIterator {
    /**
     * @param {number[]} encoding
     */
    constructor(encoding) {
        this.encoding = encoding;
        this.pair = 0;            // index of the current pair; always even
        this.left = encoding[0];  // elements of that pair not used up yet
    }

    /**
     * @param {number} n
     * @return {number}
     */
    next(n) {
        let want = n;
        while (this.pair < this.encoding.length && this.left < want) {
            want -= this.left;
            this.pair += 2;
            this.left = this.pair < this.encoding.length ? this.encoding[this.pair] : 0;
        }
        if (this.pair >= this.encoding.length) return -1;
        this.left -= want;
        return this.encoding[this.pair + 1];
    }
}
