// JavaScript has no built-in heap, so this keeps a small binary min-heap of [distance, node] pairs.
class MinHeap {
    constructor() {
        this.a = [];
    }

    get size() {
        return this.a.length;
    }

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
                let s = i;
                if (l < a.length && a[l][0] < a[s][0]) s = l;
                if (r < a.length && a[r][0] < a[s][0]) s = r;
                if (s === i) break;
                [a[s], a[i]] = [a[i], a[s]];
                i = s;
            }
        }
        return top;
    }
}

function reachableNodes(edges, maxMoves, n) {
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, cnt] of edges) {
        // Crossing an edge takes cnt + 1 steps through its chain.
        adj[u].push([v, cnt + 1]);
        adj[v].push([u, cnt + 1]);
    }
    const dist = new Array(n).fill(Infinity);
    dist[0] = 0;
    const heap = new MinHeap();
    heap.push([0, 0]);
    while (heap.size > 0) {
        const [d, u] = heap.pop();
        if (d > dist[u]) continue;
        for (const [v, w] of adj[u]) {
            if (d + w < dist[v]) {
                dist[v] = d + w;
                heap.push([dist[v], v]);
            }
        }
    }
    let reachable = dist.filter((d) => d <= maxMoves).length;
    for (const [u, v, cnt] of edges) {
        const fromU = Math.max(0, maxMoves - dist[u]);
        const fromV = Math.max(0, maxMoves - dist[v]);
        reachable += Math.min(cnt, fromU + fromV);
    }
    return reachable;
}
