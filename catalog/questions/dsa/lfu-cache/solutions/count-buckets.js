class LFUCache {
    /**
     * @param {number} capacity
     */
    constructor(capacity) {
        this.capacity = capacity;
        this.values = new Map();   // key -> value
        this.counts = new Map();   // key -> use count
        this.buckets = new Map();  // use count -> Set of keys, least recently used first
        this.minCount = 0;
    }

    use(key) {
        const count = this.counts.get(key);
        const bucket = this.buckets.get(count);
        bucket.delete(key);
        if (bucket.size === 0) {
            this.buckets.delete(count);
            if (this.minCount === count) this.minCount = count + 1;
        }
        this.counts.set(key, count + 1);
        if (!this.buckets.has(count + 1)) this.buckets.set(count + 1, new Set());
        this.buckets.get(count + 1).add(key);
    }

    /**
     * @param {number} key
     * @return {number}
     */
    get(key) {
        if (!this.values.has(key)) return -1;
        this.use(key);
        return this.values.get(key);
    }

    /**
     * @param {number} key
     * @param {number} value
     * @return {void}
     */
    put(key, value) {
        if (this.values.has(key)) {
            this.values.set(key, value);
            this.use(key);
            return;
        }
        if (this.values.size >= this.capacity) {
            const bucket = this.buckets.get(this.minCount);
            const victim = bucket.values().next().value;
            bucket.delete(victim);
            if (bucket.size === 0) this.buckets.delete(this.minCount);
            this.values.delete(victim);
            this.counts.delete(victim);
        }
        this.values.set(key, value);
        this.counts.set(key, 1);
        if (!this.buckets.has(1)) this.buckets.set(1, new Set());
        this.buckets.get(1).add(key);
        this.minCount = 1;
    }
}
