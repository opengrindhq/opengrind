class TimeMap {
    constructor() {
        // For each key, the timestamps and the values in the order they were set. Timestamps only increase.
        this.store = new Map();
    }

    /**
     * @param {string} key
     * @param {string} value
     * @param {number} timestamp
     * @return {void}
     */
    set(key, value, timestamp) {
        if (!this.store.has(key)) this.store.set(key, { times: [], values: [] });
        const history = this.store.get(key);
        history.times.push(timestamp);
        history.values.push(value);
    }

    /**
     * @param {string} key
     * @param {number} timestamp
     * @return {string}
     */
    get(key, timestamp) {
        const history = this.store.get(key);
        if (!history) return "";
        // Count the timestamps that are at or before the query; the last of them holds the answer.
        let lo = 0, hi = history.times.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (history.times[mid] <= timestamp) lo = mid + 1;
            else hi = mid;
        }
        return lo === 0 ? "" : history.values[lo - 1];
    }
}
