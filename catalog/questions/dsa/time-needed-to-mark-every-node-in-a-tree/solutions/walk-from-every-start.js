function timeTaken(edges) {
    const n = edges.length + 1;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Stepping into a node costs one step if its number is odd and two if it is even.
    const cost = Array.from({ length: n }, (_, v) => (v % 2 === 1 ? 1 : 2));
    const times = [];
    for (let start = 0; start < n; start++) {
        const marked = new Array(n).fill(-1);
        marked[start] = 0;
        const queue = [start];
        let last = 0;
        // The loop also reaches the nodes added while it runs, so the list serves as the queue.
        for (const v of queue) {
            last = Math.max(last, marked[v]);
            for (const w of adj[v]) {
                if (marked[w] < 0) {
                    marked[w] = marked[v] + cost[w];
                    queue.push(w);
                }
            }
        }
        times.push(last);
    }
    return times;
}
