class RandomizedCollection {
    constructor() {
        this.vals = [];  // every copy, packed with no gaps
        this.slots = new Map();  // value -> Set of positions in vals that hold a copy of it
    }

    insert(val) {
        if (!this.slots.has(val)) this.slots.set(val, new Set());
        const own = this.slots.get(val);
        const fresh = own.size === 0;
        own.add(this.vals.length);
        this.vals.push(val);
        return fresh;
    }

    remove(val) {
        const own = this.slots.get(val);
        if (!own) return false;
        const i = own.values().next().value;  // any copy of val will do
        own.delete(i);
        const last = this.vals.length - 1;
        if (i !== last) {
            // Move the last copy into the gap, so the list stays packed, and update where that value's copies sit.
            const moved = this.vals[last];
            this.vals[i] = moved;
            const other = this.slots.get(moved);
            other.delete(last);
            other.add(i);
        }
        this.vals.pop();
        if (own.size === 0) this.slots.delete(val);
        return true;
    }

    getRandom() {
        const pick = Math.floor(Math.random() * this.vals.length);
        return this.vals[pick];
    }
}
