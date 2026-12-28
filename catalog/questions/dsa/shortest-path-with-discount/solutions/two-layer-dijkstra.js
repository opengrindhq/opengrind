function shortestWithDiscount(n, edges) {
    const adj = Array.from({length: n + 1}, () => []);
    for (const [u, v, w] of edges) adj[u].push([v, w]);
    // dist[node][0]: coupon unused. dist[node][1]: coupon spent.
    const dist = Array.from({length: n + 1}, () => [Infinity, Infinity]);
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
        if (heap.length) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                let s = i;
                const l = 2 * i + 1, r = l + 1;
                if (l < heap.length && heap[l][0] < heap[s][0]) s = l;
                if (r < heap.length && heap[r][0] < heap[s][0]) s = r;
                if (s === i) break;
                [heap[s], heap[i]] = [heap[i], heap[s]];
                i = s;
            }
        }
        return top;
    };
    dist[1][0] = 0;
    push([0, 1, 0]);
    while (heap.length) {
        const [d, u, used] = pop();
        if (d > dist[u][used]) continue;
        for (const [v, w] of adj[u]) {
            const full = d + w;
            if (full < dist[v][used]) {
                dist[v][used] = full;
                push([full, v, used]);
            }
            const half = d + Math.floor(w / 2);
            if (used === 0 && half < dist[v][1]) {
                dist[v][1] = half;
                push([half, v, 1]);
            }
        }
    }
    return Math.min(dist[n][0], dist[n][1]);
}
