// JavaScript has no built-in heap, so this keeps a small binary max-heap in an array.
class KthLargest {
    /**
     * @param {number} k
     * @param {number[]} nums
     */
    constructor(k, nums) {
        this.k = k;
        this.heap = [];  // every value so far; heap[0] is the largest
        for (const x of nums) this.push(x);
    }

    /**
     * @param {number} val
     * @return {number}
     */
    add(val) {
        this.push(val);
        const popped = [];
        for (let i = 0; i < this.k; i++) popped.push(this.pop());
        // Later calls still need the popped values, so they all go back.
        for (const item of popped) this.push(item);
        return popped[popped.length - 1];
    }

    push(val) {
        const h = this.heap;
        h.push(val);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (h[parent] >= h[i]) break;
            [h[parent], h[i]] = [h[i], h[parent]];
            i = parent;
        }
    }

    pop() {
        const h = this.heap;
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let largest = i;
                if (l < h.length && h[l] > h[largest]) largest = l;
                if (r < h.length && h[r] > h[largest]) largest = r;
                if (largest === i) break;
                [h[largest], h[i]] = [h[i], h[largest]];
                i = largest;
            }
        }
        return top;
    }
}
