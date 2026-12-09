// How many characters of "YYYY:MM:DD:HH:MM:SS" each granularity keeps.
const CUT = { Year: 4, Month: 7, Day: 10, Hour: 13, Minute: 16, Second: 19 };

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
        const n = CUT[granularity];
        const lo = start.slice(0, n), hi = end.slice(0, n);
        const result = [];
        for (const [id, ts] of this.logs) {
            const key = ts.slice(0, n);
            if (lo <= key && key <= hi) result.push(id);
        }
        return result.sort((a, b) => a - b);
    }
}
