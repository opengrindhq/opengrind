class LFUCache {
    /**
     * @param {number} capacity
     */
    constructor(capacity) {
        this.capacity = capacity;
        this.entries = new Map();  // key -> [value, use count, tick of last use]
        this.tick = 0;
    }

    use(key) {
        this.tick++;
        const entry = this.entries.get(key);
        entry[1]++;
        entry[2] = this.tick;
    }

    /**
     * @param {number} key
     * @return {number}
     */
    get(key) {
        if (!this.entries.has(key)) return -1;
        this.use(key);
        const entry = this.entries.get(key);
        return entry[0];
    }

    /**
     * @param {number} key
     * @param {number} value
     * @return {void}
     */
    put(key, value) {
        if (this.entries.has(key)) {
            const entry = this.entries.get(key);
            entry[0] = value;
            this.use(key);
            return;
        }
        if (this.entries.size >= this.capacity) {
            let victim = null;
            let removed = null;
            for (const [k, item] of this.entries) {
                if (removed === null || item[1] < removed[1] || (item[1] === removed[1] && item[2] < removed[2])) {
                    victim = k;
                    removed = item;
                }
            }
            this.entries.delete(victim);
        }
        this.tick++;
        const entry = [value, 1, this.tick];
        this.entries.set(key, entry);
    }
}
