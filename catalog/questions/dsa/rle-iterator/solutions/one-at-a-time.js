class RLEIterator {
    /**
     * @param {number[]} encoding
     */
    constructor(encoding) {
        this.pairs = [];  // each entry is [elements not used up yet, value]
        for (let i = 0; i < encoding.length; i += 2) {
            this.pairs.push([encoding[i], encoding[i + 1]]);
        }
        this.current = 0;
    }

    /**
     * @param {number} n
     * @return {number}
     */
    next(n) {
        let want = n;
        let last = -1;
        while (want > 0 && this.current < this.pairs.length) {
            const pair = this.pairs[this.current];
            if (pair[0] === 0) {
                this.current += 1;
                continue;
            }
            pair[0] -= 1;
            last = pair[1];
            want -= 1;
        }
        return want === 0 ? last : -1;
    }
}
