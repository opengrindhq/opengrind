/**
 * @param {number} vertexCount
 * @param {number[][]} edges
 * @param {number} source
 * @return {number[]}
 */
function shortestDistances(vertexCount, edges, source) {
    const INF = 1000000000;
    const graph = Array.from({length: vertexCount}, () => []);
    for (const [u, v, w] of edges) {
        graph[u].push([v, w]);
        graph[v].push([u, w]);
    }
    const dist = new Array(vertexCount).fill(INF);
    dist[source] = 0;
    // A small binary min-heap of [distance, town] pairs.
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
    push([0, source]);
    while (heap.length > 0) {
        const [d, u] = pop();
        // An older entry for this town is still in the heap; a shorter one was already handled.
        if (d > dist[u]) continue;
        for (const [v, w] of graph[u]) {
            const arrival = d + w;
            if (arrival < dist[v]) {
                dist[v] = arrival;
                push([arrival, v]);
            }
        }
    }
    return dist;
}
