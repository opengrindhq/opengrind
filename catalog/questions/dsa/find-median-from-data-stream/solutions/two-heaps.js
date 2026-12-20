// JavaScript has no built-in heap, so this keeps a small binary heap in an array, ordered by `less`.
class Heap {
    constructor(less) {
        this.items = [];
        this.less = less;
    }

    size() {
        return this.items.length;
    }

    peek() {
        return this.items[0];
    }

    push(value) {
        const h = this.items;
        h.push(value);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!this.less(h[i], h[parent])) break;
            [h[i], h[parent]] = [h[parent], h[i]];
            i = parent;
        }
    }

    pop() {
        const h = this.items;
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let best = i;
                if (l < h.length && this.less(h[l], h[best])) best = l;
                if (r < h.length && this.less(h[r], h[best])) best = r;
                if (best === i) break;
                [h[i], h[best]] = [h[best], h[i]];
                i = best;
            }
        }
        return top;
    }
}

class MedianFinder {
    constructor() {
        this.low = new Heap((a, b) => a > b);   // the lower half, a max-heap
        this.high = new Heap((a, b) => a < b);  // the upper half, a min-heap
    }

    /**
     * @param {number} num
     * @return {void}
     */
    addNum(num) {
        // Every number goes into the lower half, and the lower half's largest crosses to the upper half.
        this.low.push(num);
        const moved = this.low.pop();
        this.high.push(moved);
        // The lower half keeps the extra number when the count is odd.
        if (this.high.size() > this.low.size()) {
            const back = this.high.pop();
            this.low.push(back);
        }
    }

    /**
     * @return {number}
     */
    findMedian() {
        if (this.low.size() > this.high.size()) return this.low.peek();
        return (this.low.peek() + this.high.peek()) / 2;
    }
}
