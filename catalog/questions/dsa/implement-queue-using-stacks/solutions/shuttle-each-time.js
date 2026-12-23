class MyQueue {
    constructor() {
        this.items = [];  // the newest value is on top
    }

    push(x) {
        this.items.push(x);
    }

    flip() {
        // Moving everything out reverses it, so the oldest value ends on top of the helper.
        const helper = [];
        while (this.items.length > 0) {
            helper.push(this.items.pop());
        }
        return helper;
    }

    pop() {
        const helper = this.flip();
        const value = helper.pop();
        while (helper.length > 0) {
            this.items.push(helper.pop());
        }
        return value;
    }

    peek() {
        const helper = this.flip();
        const value = helper[helper.length - 1];
        while (helper.length > 0) {
            this.items.push(helper.pop());
        }
        return value;
    }

    empty() {
        return this.items.length === 0;
    }
}
