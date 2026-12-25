const LEVELS = ["Year", "Month", "Day", "Hour", "Minute", "Second"];

const fields = (ts, keep) => ts.split(":").slice(0, keep).map(Number);

// Negative when a is earlier than b, 0 when they tie, positive when a is later.
const compare = (a, b) => {
    for (let i = 0; i < a.length; i++) {
        if (a[i] !== b[i]) return a[i] - b[i];
    }
    return 0;
};

class LogSystem {
    constructor() {
        this.logs = [];
    }

    /**
     * @param {number} id
     * @param {string} timestamp
     */
    put(id, timestamp) {
        this.logs.push([id, timestamp]);
    }

    /**
     * @param {string} start
     * @param {string} end
     * @param {string} granularity
     * @return {number[]}
     */
    retrieve(start, end, granularity) {
        const keep = LEVELS.indexOf(granularity) + 1;
        const lo = fields(start, keep), hi = fields(end, keep);
        const result = [];
        for (const [id, ts] of this.logs) {
            const key = fields(ts, keep);
            if (compare(lo, key) <= 0 && compare(key, hi) <= 0) result.push(id);
        }
        return result.sort((a, b) => a - b);
    }
}
