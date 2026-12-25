class CustomStack {
    /**
     * @param {number} maxSize
     */
    constructor(maxSize) {
        this.maxSize = maxSize;
        this.items = [];  // items[i] is the value at position i
        this.extra = [];  // extra[i] is owed to position i and to every position below it
    }

    /**
     * @param {number} x
     * @return {void}
     */
    push(x) {
        if (this.items.length < this.maxSize) {
            this.items.push(x);
            this.extra.push(0);
        }
    }

    /**
     * @return {number}
     */
    pop() {
        if (this.items.length === 0) return -1;
        const amount = this.extra.pop();
        const value = this.items.pop() + amount;
        if (this.extra.length > 0) this.extra[this.extra.length - 1] += amount;  // the items below are still owed it
        return value;
    }

    /**
     * @param {number} k
     * @param {number} val
     * @return {void}
     */
    increment(k, val) {
        if (this.items.length === 0) return;
        const spot = Math.min(k, this.items.length) - 1;  // the highest item this increment reaches
        this.extra[spot] += val;
    }
}
