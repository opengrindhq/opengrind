class MaxHeap {
    constructor() {
        this.items = [];
    }

    static greater(a, b) {
        return a[0] !== b[0] ? a[0] > b[0] : a[1] > b[1];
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

function topInWindows(nums, size, top) {
    const heap = new MaxHeap();
    const result = [];
    for (let i = 0; i < nums.length; i++) {
        heap.push([nums[i], i]);
        const start = i - size + 1;
        if (start < 0) continue;
        const picked = [];
        while (picked.length < top) {
            const item = heap.pop();
            if (item[1] < start) continue;
            picked.push(item);
        }
        for (const item of picked) heap.push(item);
        result.push(picked.map(item => item[0]));
    }
    return result;
}
