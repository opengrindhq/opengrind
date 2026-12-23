class MinStack {
    constructor() {
        this.values = [];
        this.mins = [];  // mins[i] is the smallest of values[0..i]
    }

    push(val) {
        const smallest = this.mins.length ? Math.min(val, this.mins[this.mins.length - 1]) : val;
        this.values.push(val);
        this.mins.push(smallest);
    }

    pop() {
        this.values.pop();
        this.mins.pop();
    }

    top() {
        return this.values[this.values.length - 1];
    }

    getMin() {
        return this.mins[this.mins.length - 1];
    }
}
