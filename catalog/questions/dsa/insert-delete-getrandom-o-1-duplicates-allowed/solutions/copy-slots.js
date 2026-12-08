class RandomizedCollection {
    constructor() {
        this.vals = [];  // every copy, packed with no gaps
        this.slots = new Map();  // value -> Set of positions in vals that hold a copy of it
    }

    insert(val) {
        if (!this.slots.has(val)) this.slots.set(val, new Set());
        const s = this.slots.get(val);
        s.add(this.vals.length);
        this.vals.push(val);
        return s.size === 1;
    }

    remove(val) {
        const s = this.slots.get(val);
        if (!s || s.size === 0) return false;
        const i = s.values().next().value;  // any copy of val will do
        s.delete(i);
        const last = this.vals.length - 1;
        if (i !== last) {
            // Move the last copy into the gap, so the list stays packed, and update where that value's copies sit.
            const moved = this.vals[last];
            this.vals[i] = moved;
            const ms = this.slots.get(moved);
            ms.delete(last);
            ms.add(i);
        }
        this.vals.pop();
        if (s.size === 0) this.slots.delete(val);
        return true;
    }

    getRandom() {
        return this.vals[Math.floor(Math.random() * this.vals.length)];
    }
}
