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
        for (const [x, copies] of this.counts) {
            const partner = value - x;
            if (partner === x) {
                if (copies >= 2) return true;
            } else if (this.counts.has(partner)) {
                return true;
            }
        }
        return false;
    }
}
