function maxScore(a, b, k) {
    const n = a.length;
    const order = Array.from({ length: n }, (_, i) => i).sort((x, y) => b[x] - b[y]);
    const heap = [];
    const push = (v) => {
        heap.push(v);
        let i = heap.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (heap[p] <= heap[i]) break;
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
                const l = 2 * i + 1, r = l + 1;
                let m = i;
                if (l < heap.length && heap[l] < heap[m]) m = l;
                if (r < heap.length && heap[r] < heap[m]) m = r;
                if (m === i) break;
                [heap[m], heap[i]] = [heap[i], heap[m]];
                i = m;
            }
        }
        return top;
    };
    let total = 0, best = 0;
    for (const i of order) {
        if (heap.length === k - 1) best = Math.max(best, (total + a[i]) * b[i]);
        push(a[i]);
        total += a[i];
        if (heap.length > k - 1) total -= pop();
    }
    return best;
}
