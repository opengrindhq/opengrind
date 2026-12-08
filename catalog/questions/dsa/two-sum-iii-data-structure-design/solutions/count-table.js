class TwoSum {
    constructor() {
        this.counts = new Map();
    }

    /**
     * @param {number} number
     * @return {void}
     */
    add(number) {
        this.counts.set(number, (this.counts.get(number) || 0) + 1);
    }

    /**
     * @param {number} value
     * @return {boolean}
     */
    find(value) {
        for (const [x, c] of this.counts) {
            const y = value - x;
            if (y === x) {
                if (c >= 2) return true;
            } else if (this.counts.has(y)) {
                return true;
            }
        }
        return false;
    }
}
