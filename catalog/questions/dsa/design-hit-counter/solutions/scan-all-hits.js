class HitCounter {
    constructor() {
        this.hits = [];  // every hit ever recorded
    }

    /**
     * @param {number} timestamp
     * @return {void}
     */
    hit(timestamp) {
        this.hits.push(timestamp);
    }

    /**
     * @param {number} timestamp
     * @return {number}
     */
    getHits(timestamp) {
        const cutoff = timestamp - 300;  // a hit at or before this second is too old
        let count = 0;
        for (const t of this.hits) {
            if (cutoff < t && t <= timestamp) count++;
        }
        return count;
    }
}
