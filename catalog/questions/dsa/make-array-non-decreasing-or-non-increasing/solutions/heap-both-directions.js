function minOperations(nums) {
    function cost(sign) {
        const heap = []; // a max-heap of kept numbers, times sign
        let total = 0;
        const push = (v) => {
            heap.push(v);
            let i = heap.length - 1;
            while (i > 0) {
                const p = (i - 1) >> 1;
                if (heap[p] >= heap[i]) break;
                [heap[p], heap[i]] = [heap[i], heap[p]];
                i = p;
            }
        };
        const pop = () => {
            const top = heap[0];
            const last = heap.pop();
            if (heap.length > 0) {
                heap[0] = last;
                let i = 0;
                for (;;) {
                    const l = 2 * i + 1;
                    const r = l + 1;
                    let m = i;
                    if (l < heap.length && heap[l] > heap[m]) m = l;
                    if (r < heap.length && heap[r] > heap[m]) m = r;
                    if (m === i) break;
                    [heap[m], heap[i]] = [heap[i], heap[m]];
                    i = m;
                }
            }
            return top;
        };
        for (const x of nums) {
            push(sign * x);
            const top = sign * heap[0]; // largest kept number when rising, smallest when falling
            const gap = sign * (top - x);
            if (gap > 0) {
                total += gap;
                pop(); // top leaves, x goes in a second time
                push(sign * x);
            }
        }
        return total;
    }
    const up = cost(1);
    const down = cost(-1);
    return Math.min(up, down);
}
