function minCostFromEachCity(n, roads, appleCost, k) {
    const adj = Array.from({length: n}, () => []);
    for (const [u, v, w] of roads) {
        adj[u].push([v, w]);
        adj[v].push([u, w]);
    }
    const answer = [];
    for (let start = 0; start < n; start++) {
        const dist = new Array(n).fill(Infinity);
        dist[start] = 0;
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
        push(0, start);
        while (heap.length > 0) {
            const [d, u] = pop();
            if (d > dist[u]) continue;
            for (const [v, w] of adj[u]) {
                if (d + w < dist[v]) {
                    dist[v] = d + w;
                    push(dist[v], v);
                }
            }
        }
        const totals = dist.map((far, city) => (k + 1) * far + appleCost[city]);
        const best = totals.reduce((a, b) => Math.min(a, b));
        answer.push(best);
    }
    return answer;
}
