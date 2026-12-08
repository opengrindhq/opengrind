// JavaScript has no built-in heap, so this keeps a small binary min-heap in an array.
class KthLargest {
    /**
     * @param {number} k
     * @param {number[]} nums
     */
    constructor(k, nums) {
        this.k = k;
        this.top = [];  // the k largest values so far; top[0] is the smallest of them
        for (const x of nums) this.add(x);
    }

    /**
     * @param {number} val
     * @return {number}
     */
    add(val) {
        if (this.top.length < this.k) {
            this.push(val);
        } else if (val > this.top[0]) {
            this.top[0] = val;
            this.siftDown(0);
        }
        return this.top[0];
    }

    push(val) {
        const h = this.top;
        h.push(val);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (h[parent] <= h[i]) break;
            [h[parent], h[i]] = [h[i], h[parent]];
            i = parent;
        }
    }

    siftDown(i) {
        const h = this.top;
        for (;;) {
            const l = 2 * i + 1, r = l + 1;
            let smallest = i;
            if (l < h.length && h[l] < h[smallest]) smallest = l;
            if (r < h.length && h[r] < h[smallest]) smallest = r;
            if (smallest === i) return;
            [h[smallest], h[i]] = [h[i], h[smallest]];
            i = smallest;
        }
    }
}
