function minCostCover(n, orders) {
    const starts = Array.from({length: n}, () => []);
    for (const [left, right, cost] of orders) starts[left].push([cost, right]);
    const best = new Array(n + 1).fill(0);
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (heap[p][0] <= heap[i][0]) break;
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
                if (l < heap.length && heap[l][0] < heap[m][0]) m = l;
                if (r < heap.length && heap[r][0] < heap[m][0]) m = r;
                if (m === i) break;
                [heap[m], heap[i]] = [heap[i], heap[m]];
                i = m;
            }
        }
        return top;
    };
    for (let k = 1; k <= n; k++) {
        const pos = k - 1;
        for (const [cost, right] of starts[pos]) push([best[pos] + cost, right]);
        while (heap[0][1] < pos) pop();
        best[k] = heap[0][0];
    }
    return best[n];
}
