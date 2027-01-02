class MinHeap {
    constructor() { this.items = []; }
    get size() { return this.items.length; }
    push(x) {
        const a = this.items;
        a.push(x);
        let i = a.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (a[p][0] <= a[i][0]) break;
            [a[p], a[i]] = [a[i], a[p]];
            i = p;
        }
    }
    pop() {
        const a = this.items;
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

function earliestArrival(n, channels, source, dest) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b, t] of channels) {
        adj[a].push([b, t]);
        adj[b].push([a, t]);
    }
    const inf = Infinity;
    const arrive = new Array(n).fill(inf);
    arrive[source] = 0;
    const heap = new MinHeap();
    heap.push([0, source]);
    while (heap.size > 0) {
        const [time, u] = heap.pop();
        if (time > arrive[u]) continue;
        if (u === dest) return time;
        for (const [v, t] of adj[u]) {
            const when = Math.max(time, t);
            if (when < arrive[v]) {
                arrive[v] = when;
                heap.push([when, v]);
            }
        }
    }
    return -1;
}
