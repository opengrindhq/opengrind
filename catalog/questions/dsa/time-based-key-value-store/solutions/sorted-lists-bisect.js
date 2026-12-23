class TimeMap {
    constructor() {
        this.times = new Map();   // key -> timestamps, in the order they were set (always increasing)
        this.values = new Map();  // key -> values, in the same order
    }

    /**
     * @param {string} key
     * @param {string} value
     * @param {number} timestamp
     * @return {void}
     */
    set(key, value, timestamp) {
        if (!this.times.has(key)) {
            this.times.set(key, []);
            this.values.set(key, []);
        }
        this.times.get(key).push(timestamp);
        this.values.get(key).push(value);
    }

    /**
     * @param {string} key
     * @param {number} timestamp
     * @return {string}
     */
    get(key, timestamp) {
        if (!this.times.has(key)) return "";
        const times = this.times.get(key), values = this.values.get(key);
        // Every time before lo is at or before the query. Every time from hi on is after it.
        let lo = 0, hi = times.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const stamp = times[mid];
            if (stamp <= timestamp) lo = mid + 1;
            else hi = mid;
        }
        return lo > 0 ? values[lo - 1] : "";
    }
}
