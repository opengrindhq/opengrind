class FirstUnique {
    /**
     * @param {number[]} nums
     */
    constructor(nums) {
        // Every value in arrival order; a repeated value is dropped from the front when it gets there.
        this.line = [];
        this.head = 0;  // index of the front of the line; values before it have been dropped
        this.count = new Map();
        for (const value of nums) this.add(value);
    }

    /**
     * @return {number}
     */
    showFirstUnique() {
        while (this.head < this.line.length && this.count.get(this.line[this.head]) > 1) {
            this.head++;  // a repeat never becomes unique again
        }
        return this.head < this.line.length ? this.line[this.head] : -1;
    }

    /**
     * @param {number} value
     * @return {void}
     */
    add(value) {
        this.count.set(value, (this.count.get(value) || 0) + 1);
        this.line.push(value);
    }
}
