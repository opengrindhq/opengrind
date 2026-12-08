class MinHeap {
    constructor() { this.a = []; }
    get size() { return this.a.length; }
    push(item) {
        const a = this.a;
        a.push(item);
        let i = a.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (a[p][0] <= a[i][0]) break;
            [a[p], a[i]] = [a[i], a[p]];
            i = p;
        }
    }
    pop() {
        const a = this.a;
        const top = a[0];
        const last = a.pop();
        if (a.length > 0) {
            a[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let m = i;
                if (l < a.length && a[l][0] < a[m][0]) m = l;
                if (r < a.length && a[r][0] < a[m][0]) m = r;
                if (m === i) break;
                [a[m], a[i]] = [a[i], a[m]];
                i = m;
            }
        }
        return top;
    }
}

function minClosedWalk(n, roads) {
    const adj = Array.from({ length: n }, () => []);
    roads.forEach(([x, y, w], i) => {
        adj[x].push([y, w, i]);
        adj[y].push([x, w, i]);
    });
    const INF = Number.MAX_SAFE_INTEGER;
    let best = -1;
    roads.forEach(([u, v, w], skip) => {
        const dist = new Array(n).fill(INF);
        dist[u] = 0;
        const heap = new MinHeap();
        heap.push([0, u]);
        while (heap.size > 0) {
            const [d, x] = heap.pop();
            if (d > dist[x]) continue;
            for (const [y, cost, i] of adj[x]) {
                if (i === skip) continue;
                if (d + cost < dist[y]) {
                    dist[y] = d + cost;
                    heap.push([dist[y], y]);
                }
            }
        }
        if (dist[v] < INF) {
            const total = w + dist[v];
            if (best === -1 || total < best) best = total;
        }
    });
    return best;
}
