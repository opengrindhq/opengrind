/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function countRestrictedPaths(n, edges) {
    const MOD = 1000000007;
    const graph = Array.from({ length: n + 1 }, () => []);
    for (const [u, v, w] of edges) {
        graph[u].push([v, w]);
        graph[v].push([u, w]);
    }

    // A small binary heap of [distance, node] pairs, ordered by distance.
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
                const left = 2 * i + 1, right = left + 1;
                let smallest = i;
                if (left < heap.length && heap[left][0] < heap[smallest][0]) smallest = left;
                if (right < heap.length && heap[right][0] < heap[smallest][0]) smallest = right;
                if (smallest === i) break;
                [heap[smallest], heap[i]] = [heap[i], heap[smallest]];
                i = smallest;
            }
        }
        return top;
    };

    // Shortest weighted distance from every node to node n.
    const dist = new Array(n + 1).fill(Infinity);
    dist[n] = 0;
    push([0, n]);
    while (heap.length > 0) {
        const [d, u] = pop();
        if (d > dist[u]) continue; // Out of date: a shorter distance for u was already handled.
        for (const [v, w] of graph[u]) {
            const through = d + w;
            if (through < dist[v]) {
                dist[v] = through;
                push([through, v]);
            }
        }
    }

    // Nodes nearest to node n are finished first, so every neighbour that is strictly nearer is ready.
    const order = [];
    for (let u = 1; u <= n; u++) order.push(u);
    order.sort((a, b) => dist[a] - dist[b]);
    const ways = new Array(n + 1).fill(0);
    ways[n] = 1;
    for (const node of order) {
        for (const [nxt] of graph[node]) {
            if (dist[nxt] < dist[node]) ways[node] = (ways[node] + ways[nxt]) % MOD;
        }
    }
    return ways[1];
}
