class MaxHeap {
    constructor() {
        this.items = [];
    }

    static greater(a, b) {
        return a[0] !== b[0] ? a[0] > b[0] : a[1] > b[1];
    }

    peek() {
        return this.items[0];
    }

    push(item) {
        const h = this.items;
        h.push(item);
        let i = h.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (!MaxHeap.greater(h[i], h[p])) break;
            [h[i], h[p]] = [h[p], h[i]];
            i = p;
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
                const l = 2 * i + 1;
                const r = l + 1;
                let best = i;
                if (l < h.length && MaxHeap.greater(h[l], h[best])) best = l;
                if (r < h.length && MaxHeap.greater(h[r], h[best])) best = r;
                if (best === i) break;
                [h[i], h[best]] = [h[best], h[i]];
                i = best;
            }
        }
        return top;
    }
}

/**
 * @param {number[]} nums
 * @param {number} size
 * @param {number} top
 * @return {number[][]}
 */
function topInWindows(nums, size, top) {
    const heap = new MaxHeap(); // [value, position], the largest value comes out first
    const result = [];
    for (let i = 0; i < nums.length; i++) {
        heap.push([nums[i], i]);
        const start = i - size + 1; // the window is start..i
        if (start < 0) continue;
        const picked = []; // positions of this window's largest values, largest first
        while (picked.length < top) {
            while (heap.peek()[1] < start) heap.pop(); // left of the window, so never needed again
            picked.push(heap.pop()[1]);
        }
        for (const pos of picked) heap.push([nums[pos], pos]); // the next window may need it too
        result.push(picked.map(pos => nums[pos]));
    }
    return result;
}
