function kMaxSumCombinations(a, b, k) {
    a = [...a].sort((x, y) => x - y);
    b = [...b].sort((x, y) => x - y);
    const n = a.length;
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let c = heap.length - 1;
        while (c > 0) {
            const p = (c - 1) >> 1;
            if (heap[p][0] >= heap[c][0]) break;
            [heap[p], heap[c]] = [heap[c], heap[p]];
            c = p;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let p = 0;
            for (;;) {
                const l = 2 * p + 1;
                const r = l + 1;
                let m = p;
                if (l < heap.length && heap[l][0] > heap[m][0]) m = l;
                if (r < heap.length && heap[r][0] > heap[m][0]) m = r;
                if (m === p) break;
                [heap[p], heap[m]] = [heap[m], heap[p]];
                p = m;
            }
        }
        return top;
    };
    // Start every row at its largest partner, then walk each row down one step at a time.
    const heads = a.map((x) => x + b[n - 1]);
    for (let i = 0; i < n; i++) push([heads[i], i, n - 1]);
    const out = [];
    for (let t = 0; t < k; t++) {
        const [best, i, j] = pop();
        out.push(best);
        if (j > 0) {
            const partner = b[j - 1];
            const lower = a[i] + partner;
            push([lower, i, j - 1]);
        }
    }
    return out;
}
