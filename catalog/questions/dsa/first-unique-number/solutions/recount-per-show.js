class FirstUnique {
    /**
     * @param {number[]} nums
     */
    constructor(nums) {
        this.line = [...nums];  // every value in arrival order
    }

    /**
     * @return {number}
     */
    showFirstUnique() {
        const counts = new Map();
        for (const value of this.line) counts.set(value, (counts.get(value) || 0) + 1);
        for (let i = 0; i < this.line.length; i++) {
            if (counts.get(this.line[i]) === 1) return this.line[i];
        }
        return -1;
    }

    /**
     * @param {number} value
     * @return {void}
     */
    add(value) {
        this.line.push(value);
    }
}
