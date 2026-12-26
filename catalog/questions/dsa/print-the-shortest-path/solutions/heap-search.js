class MinHeap {
    constructor() {
        this.items = [];
    }

    size() {
        return this.items.length;
    }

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
            for (;;) {
                const left = 2 * i + 1;
                const right = left + 1;
                let s = i;
                if (left < a.length && a[left][0] < a[s][0]) s = left;
                if (right < a.length && a[right][0] < a[s][0]) s = right;
                if (s === i) break;
                [a[s], a[i]] = [a[i], a[s]];
                i = s;
            }
        }
        return top;
    }
}

function shortestRoute(n, edges) {
    const graph = Array.from({ length: n + 1 }, () => []);
    for (const [a, b, w] of edges) {
        graph[a].push([b, w]);
        graph[b].push([a, w]);
    }
    const best = new Array(n + 1).fill(Infinity);
    const cameFrom = new Array(n + 1).fill(0);
    const heap = new MinHeap();
    best[1] = 0;
    heap.push([0, 1]);
    while (heap.size() > 0) {
        const [dist, town] = heap.pop();
        if (dist > best[town]) continue;
        for (const [nxt, w] of graph[town]) {
            const arrival = dist + w;
            if (arrival < best[nxt]) {
                best[nxt] = arrival;
                cameFrom[nxt] = town;
                heap.push([arrival, nxt]);
            }
        }
    }
    if (best[n] === Infinity) return [-1];
    const route = [];
    for (let t = n; t !== 1; t = cameFrom[t]) route.push(t);
    route.push(1);
    route.reverse();
    return [best[n], ...route];
}
