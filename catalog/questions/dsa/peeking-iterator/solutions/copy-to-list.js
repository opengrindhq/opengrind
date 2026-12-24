class PeekingIterator {
    constructor(iterator) {
        // Drain the iterator into a list once, then walk the list with a position.
        this.values = [];
        while (iterator.hasNext()) this.values.push(iterator.next());
        this.pos = 0;
    }

    peek() {
        return this.values[this.pos];
    }

    next() {
        const value = this.values[this.pos];
        this.pos += 1;
        return value;
    }

    hasNext() {
        return this.pos < this.values.length;
    }
}
