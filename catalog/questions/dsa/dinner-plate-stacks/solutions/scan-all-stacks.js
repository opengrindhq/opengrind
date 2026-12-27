class DinnerPlates {
    /**
     * @param {number} capacity
     */
    constructor(capacity) {
        this.capacity = capacity;
        this.stacks = [];
    }

    /**
     * @param {number} val
     * @return {void}
     */
    push(val) {
        for (let i = 0; i < this.stacks.length; i++) {
            if (this.stacks[i].length < this.capacity) {
                this.stacks[i].push(val);
                return;
            }
        }
        this.stacks.push([val]);
    }

    /**
     * @return {number}
     */
    pop() {
        for (let i = this.stacks.length - 1; i >= 0; i--) {
            if (this.stacks[i].length > 0) return this.stacks[i].pop();
        }
        return -1;
    }

    /**
     * @param {number} index
     * @return {number}
     */
    popAtStack(index) {
        if (index >= this.stacks.length || this.stacks[index].length === 0) return -1;
        return this.stacks[index].pop();
    }
}
