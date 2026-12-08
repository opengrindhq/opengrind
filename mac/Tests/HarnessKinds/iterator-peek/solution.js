class Peeker {
    constructor(it) {
        this.it = it;
        this.ahead = it.hasNext() ? it.next() : null;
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
