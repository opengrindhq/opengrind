class StreamSet {
    constructor() {
        this.seen = new Set();
    }

    add(value) {
        this.seen.add(value);
    }

    contains(value) {
        return this.seen.has(value);
    }
}
