class FreqStack {
    constructor() {
        this.items = [];
    }

    /**
     * @param {number} val
     * @return {void}
     */
    push(val) {
        this.items.push(val);
    }

    /**
     * @return {number}
     */
    pop() {
        const counts = new Map();
        for (const v of this.items) counts.set(v, (counts.get(v) || 0) + 1);
        const copies = this.items.map((v) => counts.get(v));  // copies[i]: how many times items[i] is in the stack
        let best = 0;
        for (const c of copies) best = Math.max(best, c);
        // The last position holding a most frequent value is the one nearest the top.
        let i = this.items.length - 1;
        while (copies[i] !== best) i--;
        return this.items.splice(i, 1)[0];
    }
}
