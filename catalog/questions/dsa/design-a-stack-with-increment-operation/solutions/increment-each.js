class CustomStack {
    /**
     * @param {number} maxSize
     */
    constructor(maxSize) {
        this.maxSize = maxSize;
        this.items = [];
    }

    /**
     * @param {number} x
     * @return {void}
     */
    push(x) {
        if (this.items.length < this.maxSize) this.items.push(x);
    }

    /**
     * @return {number}
     */
    pop() {
        if (this.items.length === 0) return -1;
        return this.items.pop();
    }

    /**
     * @param {number} k
     * @param {number} val
     * @return {void}
     */
    increment(k, val) {
        const count = Math.min(k, this.items.length);  // a short stack has fewer than k items
        for (let i = 0; i < count; i++) this.items[i] += val;
    }
}
