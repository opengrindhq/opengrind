class AllOne {
    constructor() {
        this.counts = new Map();  // key -> its count
    }

    inc(key) {
        this.counts.set(key, (this.counts.get(key) ?? 0) + 1);
    }

    dec(key) {
        this.counts.set(key, this.counts.get(key) - 1);
        if (this.counts.get(key) === 0) this.counts.delete(key);
    }

    getMaxKey() {
        let best = "";
        let highest = 0;
        for (const [stored, count] of this.counts) {
            if (count > highest) {
                best = stored;
                highest = count;
            }
        }
        return best;
    }

    getMinKey() {
        let best = "";
        let lowest = Infinity;
        for (const [stored, count] of this.counts) {
            if (count < lowest) {
                best = stored;
                lowest = count;
            }
        }
        return best;
    }
}
