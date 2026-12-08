class PeekingIterator {
    constructor(iterator) {
        this.it = iterator;
        // The value next() will return, read ahead of time; null once the iterator is empty.
        this.ahead = iterator.hasNext() ? iterator.next() : null;
    }

    peek() {
        return this.ahead;
    }

    next() {
        const value = this.ahead;
        this.ahead = this.it.hasNext() ? this.it.next() : null;
        return value;
    }

    hasNext() {
        return this.ahead !== null;
    }
}
