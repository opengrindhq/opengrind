class HitCounter {
    constructor() {
        this.hits = [];
        this.head = 0;
    }

    hit(timestamp) {
        this.hits.push(timestamp);
    }

    getHits(timestamp) {
        while (this.head < this.hits.length && this.hits[this.head] <= timestamp - 300) {
            this.head++;
        }
        return this.hits.length - this.head;
    }
}
