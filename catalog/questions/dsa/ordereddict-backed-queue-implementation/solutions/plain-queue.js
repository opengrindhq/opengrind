class OrderedQueue {
    constructor() {
        this.line = []; // every value that joined, in arrival order
        this.head = 0; // the front of the queue; values before it have left
    }

    enqueue(value) {
        for (let i = this.head; i < this.line.length; i++) {
            const waiting = this.line[i];
            if (waiting === value) return false;
        }
        this.line.push(value);
        return true;
    }

    dequeue() {
        if (this.head === this.line.length) return -1;
        const front = this.line[this.head];
        this.head++;
        return front;
    }

    contains(value) {
        for (let i = this.head; i < this.line.length; i++) {
            const waiting = this.line[i];
            if (waiting === value) return true;
        }
        return false;
    }
}
