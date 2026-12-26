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
        let answer;
        if (this.pair >= this.encoding.length) {
            answer = -1;
        } else {
            this.left -= want;
            answer = this.encoding[this.pair + 1];
        }
        return answer;
    }
}
