function treeDiameter(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Breadth-first search from start: the farthest node reached, and its distance.
    const farthest = (start) => {
        const dist = new Array(n).fill(-1);
        dist[start] = 0;
        const queue = [start];
        let head = 0;
        let far = start;
        while (head < queue.length) {
            const node = queue[head++];
            if (dist[node] > dist[far]) far = node;
            for (const nxt of adj[node]) {
                if (dist[nxt] < 0) {
                    dist[nxt] = dist[node] + 1;
                    queue.push(nxt);
                }
            }
        }
        return [far, dist[far]];
    };
    const end = farthest(0)[0];
    const [far, diameter] = farthest(end); // a longest path runs from end to far
    return diameter;
}
