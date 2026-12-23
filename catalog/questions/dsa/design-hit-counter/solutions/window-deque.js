class HitCounter {
    constructor() {
        this.hits = [];  // hits in arrival order
        this.head = 0;  // index of the oldest hit still counted; hits before it have been dropped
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
        while (this.head < this.hits.length && this.hits[this.head] <= cutoff) {
            this.head++;
        }
        const count = this.hits.length - this.head;
        return count;
    }
}
