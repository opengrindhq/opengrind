class Graph {
    constructor(n, edges) {
        this.n = n;
        this.out = Array.from({length: n}, () => []);  // out[u]: [end, cost] for each edge leaving u
        for (const edge of edges) this.addEdge(edge);
    }

    addEdge(edge) {
        const [start, end, cost] = edge;
        this.out[start].push([end, cost]);
    }

    shortestPath(node1, node2) {
        const INF = Infinity;
        const dist = new Array(this.n).fill(INF);
        const settled = new Array(this.n).fill(false);
        dist[node1] = 0;
        for (let round = 0; round < this.n; round++) {
            let u = -1;
            for (let v = 0; v < this.n; v++) {
                if (!settled[v] && dist[v] < INF && (u === -1 || dist[v] < dist[u])) u = v;
            }
            if (u === -1) break;
            settled[u] = true;
            for (const [v, cost] of this.out[u]) {
                const through = dist[u] + cost;  // the cost of reaching v by way of u
                if (through < dist[v]) dist[v] = through;
            }
        }
        return dist[node2] < INF ? dist[node2] : -1;
    }
}
