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
        const route = [sink];
        while (route[route.length - 1] !== source) route.push(parent[route[route.length - 1]]);
        route.reverse();
        let push = Infinity;
        for (let i = 1; i < route.length; i++) {
            push = Math.min(push, residual[route[i - 1]][route[i]]);
        }
        for (let i = 1; i < route.length; i++) {
            const u = route[i - 1], v = route[i];
            residual[u][v] -= push;
            residual[v][u] += push;
        }
        total += push;
    }
}
