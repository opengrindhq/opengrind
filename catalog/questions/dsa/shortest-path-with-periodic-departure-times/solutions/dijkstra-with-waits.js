function earliestArrival(n, edges, periods, src, des) {
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, w] of edges) {
        adj[u].push([v, w]);
        adj[v].push([u, w]);
    }
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent][0] <= heap[i][0]) break;
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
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
    const inf = 2 ** 62;
    const best = new Array(n).fill(inf);
    best[src] = 0;
    push([0, src]);
    while (heap.length > 0) {
        const [t, u] = pop();
        if (t > best[u]) continue;
        if (u === des) return t;
        const p = periods[u];
        const leave = Math.ceil(t / p) * p;
        for (const [v, w] of adj[u]) {
            const arrive = leave + w;
            if (arrive < best[v]) {
                best[v] = arrive;
                push([arrive, v]);
            }
        }
    }
    return -1;
}
