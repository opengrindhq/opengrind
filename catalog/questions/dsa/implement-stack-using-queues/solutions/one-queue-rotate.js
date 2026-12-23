class MyStack {
    constructor() {
        this.queue = [];  // the newest value is at the front
    }

    push(x) {
        this.queue.push(x);
        // Move the older values behind the new one, so the front is always the newest.
        for (let i = 1; i < this.queue.length; i++) {
            this.queue.push(this.queue.shift());
        }
    }

    pop() {
        return this.queue.shift();
    }

    top() {
        return this.queue[0];
    }

    empty() {
        return this.queue.length === 0;
    }
}
