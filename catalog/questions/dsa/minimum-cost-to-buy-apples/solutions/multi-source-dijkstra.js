function minCostFromEachCity(n, roads, appleCost, k) {
    const adj = Array.from({length: n}, () => []);
    for (const [u, v, w] of roads) {
        const cost = (k + 1) * w;
        adj[u].push([v, cost]);
        adj[v].push([u, cost]);
    }
    const dist = appleCost.slice();
    const heap = [];
    const push = (d, x) => {
        heap.push([d, x]);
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
    for (let i = 0; i < n; i++) push(dist[i], i);
    while (heap.length > 0) {
        const [d, u] = pop();
        if (d > dist[u]) continue;
        for (const [v, cost] of adj[u]) {
            const total = d + cost;
            if (total < dist[v]) {
                dist[v] = total;
                push(total, v);
            }
        }
    }
    return dist;
}
