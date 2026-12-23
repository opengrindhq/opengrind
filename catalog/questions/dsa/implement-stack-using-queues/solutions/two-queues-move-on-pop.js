class MyStack {
    constructor() {
        this.q1 = [];  // holds every value, oldest at the front
        this.q2 = [];  // empty between calls; takes the older values out of the way
    }

    push(x) {
        this.q1.push(x);
    }

    moveOlder() {
        // The last value left in q1 is the newest one.
        while (this.q1.length > 1) {
            this.q2.push(this.q1.shift());
        }
    }

    pop() {
        this.moveOlder();
        const value = this.q1.shift();
        [this.q1, this.q2] = [this.q2, this.q1];
        return value;
    }

    top() {
        this.moveOlder();
        const value = this.q1[0];
        // The newest value stays in the stack, so it goes behind the older ones again.
        this.q2.push(this.q1.shift());
        [this.q1, this.q2] = [this.q2, this.q1];
        return value;
    }

    empty() {
        return this.q1.length === 0;
    }
}
