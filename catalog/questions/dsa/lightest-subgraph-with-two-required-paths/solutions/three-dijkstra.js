// JavaScript has no built-in heap, so the search keeps a small binary min-heap of [distance, node] pairs.
function minimumWeight(n, edges, src1, src2, dest) {
    const forward = Array.from({length: n}, () => []);
    const backward = Array.from({length: n}, () => []);
    for (const [a, b, w] of edges) {
        forward[a].push([b, w]);
        backward[b].push([a, w]);
    }

    const dijkstra = (graph, start) => {
        const dist = new Array(n).fill(Infinity);
        dist[start] = 0;
        const heap = [];
        const push = (item) => {
            heap.push(item);
            let i = heap.length - 1;
            while (i > 0) {
                const parent = (i - 1) >> 1;
                if (heap[parent][0] <= heap[i][0]) break;
                [heap[parent], heap[i]] = [heap[i], heap[parent]];
                i = parent;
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
                    let smallest = i;
                    if (l < heap.length && heap[l][0] < heap[smallest][0]) smallest = l;
                    if (r < heap.length && heap[r][0] < heap[smallest][0]) smallest = r;
                    if (smallest === i) break;
                    [heap[smallest], heap[i]] = [heap[i], heap[smallest]];
                    i = smallest;
                }
            }
            return top;
        };
        push([0, start]);
        while (heap.length > 0) {
            const [d, u] = pop();
            if (d > dist[u]) continue;
            for (const [v, w] of graph[u]) {
                if (d + w < dist[v]) {
                    dist[v] = d + w;
                    push([dist[v], v]);
                }
            }
        }
        return dist;
    };

    const fromSrc1 = dijkstra(forward, src1);
    const fromSrc2 = dijkstra(forward, src2);
    const toDest = dijkstra(backward, dest);
    let best = Infinity;
    for (let v = 0; v < n; v++) {
        if (fromSrc1[v] < Infinity && fromSrc2[v] < Infinity && toDest[v] < Infinity) {
            const total = fromSrc1[v] + fromSrc2[v] + toDest[v];
            best = Math.min(best, total);
        }
    }
    return best < Infinity ? best : -1;
}
