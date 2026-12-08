class MyQueue {
    constructor() {
        this.inbox = [];   // new values land here, newest last
        this.outbox = [];  // the oldest value is last, ready to pop or peek
    }

    push(x) {
        this.inbox.push(x);
    }

    refill() {
        if (this.outbox.length === 0) {
            while (this.inbox.length > 0) {
                this.outbox.push(this.inbox.pop());
            }
        }
    }

    pop() {
        this.refill();
        return this.outbox.pop();
    }

    peek() {
        this.refill();
        return this.outbox[this.outbox.length - 1];
    }

    empty() {
        return this.inbox.length === 0 && this.outbox.length === 0;
    }
}
