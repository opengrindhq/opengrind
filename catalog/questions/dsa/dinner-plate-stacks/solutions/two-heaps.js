// JavaScript has no built-in heap, so this keeps a small binary min-heap in an array.
class MinHeap {
    constructor() {
        this.a = [];
    }

    get size() {
        return this.a.length;
    }

    peek() {
        return this.a[0];
    }

    push(x) {
        const a = this.a;
        a.push(x);
        let i = a.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (a[p] <= a[i]) break;
            [a[p], a[i]] = [a[i], a[p]];
            i = p;
        }
    }

    pop() {
        const a = this.a;
        const top = a[0];
        const last = a.pop();
        if (a.length > 0) {
            a[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let s = i;
                if (l < a.length && a[l] < a[s]) s = l;
                if (r < a.length && a[r] < a[s]) s = r;
                if (s === i) break;
                [a[s], a[i]] = [a[i], a[s]];
                i = s;
            }
        }
        return top;
    }
}

class DinnerPlates {
    /**
     * @param {number} capacity
     */
    constructor(capacity) {
        this.capacity = capacity;
        this.stacks = [];
        this.hasRoom = new MinHeap();    // stack indices that may have room
        this.hasPlates = new MinHeap();  // negated stack indices: the rightmost comes out first
    }

    take(i) {
        const value = this.stacks[i].pop();
        this.hasRoom.push(i);
        return value;
    }

    /**
     * @param {number} val
     * @return {void}
     */
    push(val) {
        let leftmost = 0;
        while (this.hasRoom.size > 0) {
            leftmost = this.hasRoom.peek();
            const filled = this.stacks[leftmost].length;
            if (filled < this.capacity) break;
            this.hasRoom.pop();  // full now, so it has no room
        }
        if (this.hasRoom.size === 0) {
            leftmost = this.stacks.length;
            this.stacks.push([]);
            this.hasRoom.push(leftmost);
        }
        this.stacks[leftmost].push(val);
        this.hasPlates.push(-leftmost);
    }

    /**
     * @return {number}
     */
    pop() {
        while (this.hasPlates.size > 0) {
            const rightmost = -this.hasPlates.peek();
            const plates = this.stacks[rightmost].length;
            if (plates > 0) return this.take(rightmost);
            this.hasPlates.pop();  // empty now, so it has no plates
        }
        return -1;
    }

    /**
     * @param {number} index
     * @return {number}
     */
    popAtStack(index) {
        if (index >= this.stacks.length || this.stacks[index].length === 0) return -1;
        return this.take(index);
    }
}
