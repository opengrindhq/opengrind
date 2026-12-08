class FreqStack {
    constructor() {
        this.count = new Map();  // how many times each value is in the stack now
        this.groups = new Map();  // groups.get(f): the values whose count reached f, newest last
        this.maxCount = 0;
    }

    /**
     * @param {number} val
     * @return {void}
     */
    push(val) {
        const f = (this.count.get(val) || 0) + 1;
        this.count.set(val, f);
        if (!this.groups.has(f)) this.groups.set(f, []);
        this.groups.get(f).push(val);
        this.maxCount = Math.max(this.maxCount, f);
    }

    /**
     * @return {number}
     */
    pop() {
        const group = this.groups.get(this.maxCount);
        const val = group.pop();
        this.count.set(val, this.count.get(val) - 1);
        if (group.length === 0) this.maxCount--;
        return val;
    }
}
