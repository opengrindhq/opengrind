class OrderedQueue {
    constructor() {
        this.items = new Map();
    }

    enqueue(value) {
        if (this.items.has(value)) return false;
        this.items.set(value, true);
        return true;
    }

    dequeue() {
        if (this.items.size === 0) return -1;
        const front = this.items.keys().next().value;
        this.items.delete(front);
        return front;
    }

    contains(value) {
        return this.items.has(value);
    }
}
