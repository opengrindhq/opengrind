function shortestWithDiscount(n, edges) {
    // Plain cheapest route from node 1 to node n, where edge i costs prices[i].
    const cheapest = (prices) => {
        const adj = Array.from({length: n + 1}, () => []);
        edges.forEach(([a, b], i) => adj[a].push([b, prices[i]]));
        const dist = new Array(n + 1).fill(Infinity);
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
        dist[1] = 0;
        push([0, 1]);
        while (heap.length) {
            const [d, a] = pop();
            if (d > dist[a]) continue;
            for (const [b, price] of adj[a]) {
                if (d + price < dist[b]) {
                    dist[b] = d + price;
                    push([d + price, b]);
                }
            }
        }
        return dist[n];
    };

    const prices = edges.map((edge) => edge[2]);
    // First the walk that uses no coupon at all.
    let best = cheapest(prices);
    for (let i = 0; i < edges.length; i++) {
        const w = edges[i][2];
        const half = Math.floor(w / 2);
        prices[i] = half;
        const cost = cheapest(prices);
        best = Math.min(best, cost);
        prices[i] = w;
    }
    return best;
}
