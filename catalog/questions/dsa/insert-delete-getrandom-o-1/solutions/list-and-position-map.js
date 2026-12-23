class RandomizedSet {
    constructor() {
        this.vals = [];
        this.pos = new Map();  // value -> its index in vals
    }

    insert(val) {
        if (this.pos.has(val)) return false;
        this.pos.set(val, this.vals.length);
        this.vals.push(val);
        return true;
    }

    remove(val) {
        if (!this.pos.has(val)) return false;
        const i = this.pos.get(val);
        this.pos.delete(val);
        const last = this.vals.pop();
        // Move the last value into the gap, so the list stays packed.
        if (i < this.vals.length) {
            this.vals[i] = last;
            this.pos.set(last, i);
        }
        return true;
    }

    getRandom() {
        const pick = Math.floor(Math.random() * this.vals.length);
        return this.vals[pick];
    }
}
