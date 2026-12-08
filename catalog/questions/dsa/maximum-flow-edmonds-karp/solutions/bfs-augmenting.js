function maxFlow(capacity, source, sink) {
    const n = capacity.length;
    const residual = capacity.map(row => row.slice());
    let total = 0;
    while (true) {
        const parent = new Array(n).fill(-1);
        parent[source] = source;
        const queue = [source];
        let head = 0;
        while (head < queue.length && parent[sink] === -1) {
            const u = queue[head++];
            for (let v = 0; v < n; v++) {
                if (parent[v] === -1 && residual[u][v] > 0) {
                    parent[v] = u;
                    queue.push(v);
                }
            }
        }
        if (parent[sink] === -1) return total;
        let push = Infinity;
        for (let v = sink; v !== source; v = parent[v]) {
            push = Math.min(push, residual[parent[v]][v]);
        }
        for (let v = sink; v !== source; v = parent[v]) {
            residual[parent[v]][v] -= push;
            residual[v][parent[v]] += push;
        }
        total += push;
    }
}
