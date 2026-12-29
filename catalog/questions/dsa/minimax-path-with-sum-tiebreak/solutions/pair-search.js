function minimaxPath(n, edges, source, destination) {
    // First pass: add edges, lightest first, until source and destination are joined.
    const uf = Array.from({length: n}, (_, i) => i);
    const root = (x) => {
        while (uf[x] !== x) {
            uf[x] = uf[uf[x]];
            x = uf[x];
        }
        return x;
    };
    const byWeight = [...edges].sort((e, f) => e[2] - f[2]);
    let bottleneck = -1;
    for (const [a, b, weight] of byWeight) {
        const ra = root(a), rb = root(b);
        if (ra !== rb) uf[ra] = rb;
        if (root(source) === root(destination)) {
            bottleneck = weight;
            break;
        }
    }
    if (bottleneck < 0) return [];

    // Second pass: the smallest total, using only edges no heavier than the bottleneck.
    const graph = Array.from({length: n}, () => []);
    for (const [i, j, cost] of edges) {
        if (cost <= bottleneck) {
            graph[i].push([j, cost]);
            graph[j].push([i, cost]);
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
            const reached = d + w;
            if (dist[v] < 0 || reached < dist[v]) {
                dist[v] = reached;
                parent[v] = u;
                push([reached, v]);
            }
        }
    }

    const path = [];
    for (let node = destination; node !== -1; node = parent[node]) path.push(node);
    path.reverse();
    return [bottleneck, dist[destination], ...path];
}
