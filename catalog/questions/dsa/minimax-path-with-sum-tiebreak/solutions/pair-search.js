function minimaxPath(n, edges, source, destination) {
    const uf = Array.from({length: n}, (_, i) => i);
    const root = (x) => {
        while (uf[x] !== x) {
            uf[x] = uf[uf[x]];
            x = uf[x];
        }
        return x;
    };
    const byWeight = [...edges].sort((a, b) => a[2] - b[2]);
    let bottleneck = -1;
    for (const [u, v, w] of byWeight) {
        const ru = root(u), rv = root(v);
        if (ru !== rv) uf[ru] = rv;
        if (root(source) === root(destination)) {
            bottleneck = w;
            break;
        }
    }
    if (bottleneck < 0) return [];
    const graph = Array.from({length: n}, () => []);
    for (const [u, v, w] of edges) {
        if (w <= bottleneck) {
            graph[u].push([v, w]);
            graph[v].push([u, w]);
        }
    }
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (heap[p][0] <= heap[i][0]) break;
            [heap[i], heap[p]] = [heap[p], heap[i]];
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
                [heap[i], heap[m]] = [heap[m], heap[i]];
                i = m;
            }
        }
        return top;
    };
    const dist = new Array(n).fill(-1);
    const parent = new Array(n).fill(-1);
    dist[source] = 0;
    push([0, source]);
    while (heap.length > 0) {
        const [d, u] = pop();
        if (d !== dist[u]) continue;
        for (const [v, w] of graph[u]) {
            const nd = d + w;
            if (dist[v] < 0 || nd < dist[v]) {
                dist[v] = nd;
                parent[v] = u;
                push([nd, v]);
            }
        }
    }
    const path = [];
    for (let v = destination; v !== -1; v = parent[v]) path.push(v);
    path.reverse();
    return [bottleneck, dist[destination], ...path];
}
