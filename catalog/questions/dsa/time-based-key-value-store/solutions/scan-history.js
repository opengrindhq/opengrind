class TimeMap {
    constructor() {
        this.history = new Map();  // key -> its [timestamp, value] entries, oldest first
    }

    /**
     * @param {string} key
     * @param {string} value
     * @param {number} timestamp
     * @return {void}
     */
    set(key, value, timestamp) {
        if (!this.history.has(key)) this.history.set(key, []);
        this.history.get(key).push([timestamp, value]);
    }

    /**
     * @param {string} key
     * @param {number} timestamp
     * @return {string}
     */
    get(key, timestamp) {
        const entries = this.history.get(key) ?? [];
        // Walk back from the newest entry until one is not too late.
        for (let i = entries.length - 1; i >= 0; i--) {
            const [stamp, stored] = entries[i];
            if (stamp <= timestamp) return stored;
        }
        return "";
    }
}
