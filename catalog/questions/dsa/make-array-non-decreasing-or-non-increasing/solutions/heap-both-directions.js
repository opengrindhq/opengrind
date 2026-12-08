function minOperations(nums) {
    function cost(sign) {
        const heap = [];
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
            const y = sign * x;
            push(y);
            if (heap[0] > y) {
                total += heap[0] - y;
                pop();
                push(y);
            }
        }
        return total;
    }
    return Math.min(cost(1), cost(-1));
}
