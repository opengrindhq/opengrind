class MinHeap {
    constructor() { this.items = []; }
    get size() { return this.items.length; }
    push(item) {
        const a = this.items;
        a.push(item);
        let i = a.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (a[parent][0] <= a[i][0]) break;
            [a[parent], a[i]] = [a[i], a[parent]];
            i = parent;
        }
    }
    pop() {
        const a = this.items;
        const top = a[0];
        const last = a.pop();
        if (a.length > 0) {
            a[0] = last;
            let i = 0;
            while (true) {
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

function minProductPath(n, edges, src, dest) {
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, w] of edges) adj[u].push([v, w]);
    const best = new Array(n).fill(-1);
    const done = new Array(n).fill(false);
    const heap = new MinHeap();
    best[src] = 1;
    heap.push([1, src]);
    while (heap.size > 0) {
        const [prod, u] = heap.pop();
        if (done[u]) continue;
        done[u] = true;
        if (u === dest) return prod;
        for (const [v, w] of adj[u]) {
            const next = prod * w;
            if (!done[v] && (best[v] < 0 || next < best[v])) {
                best[v] = next;
                heap.push([next, v]);
            }
        }
    }
    return -1;
}
