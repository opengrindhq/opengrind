// JavaScript has no built-in heap, so this keeps a small max-heap in an array.
class MaxHeap {
    constructor(values) {
        this.items = values.slice();
        for (let i = (this.items.length >> 1) - 1; i >= 0; i--) this.siftDown(i);
    }

    top() {
        return this.items[0];
    }

    replaceTop(value) {
        this.items[0] = value;
        this.siftDown(0);
    }

    siftDown(i) {
        const h = this.items;
        for (;;) {
            const l = 2 * i + 1, r = l + 1;
            let big = i;
            if (l < h.length && h[l] > h[big]) big = l;
            if (r < h.length && h[r] > h[big]) big = r;
            if (big === i) return;
            [h[big], h[i]] = [h[i], h[big]];
            i = big;
        }
    }
}

/**
 * @param {number[]} piles
 * @param {number} k
 * @return {number}
 */
function minStoneSum(piles, k) {
    const heap = new MaxHeap(piles);
    for (let op = 0; op < k; op++) {
        const size = heap.top();
        const removed = Math.floor(size / 2);
        const kept = size - removed;  // an odd pile keeps the larger part
        heap.replaceTop(kept);
    }
    return heap.items.reduce((a, b) => a + b, 0);
}
