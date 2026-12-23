class MinStack {
    constructor() {
        this.values = [];
    }

    push(val) {
        this.values.push(val);
    }

    pop() {
        this.values.pop();
    }

    top() {
        return this.values[this.values.length - 1];
    }

    getMin() {
        let smallest = this.values[0];
        for (const val of this.values) smallest = Math.min(smallest, val);
        return smallest;
    }
}
