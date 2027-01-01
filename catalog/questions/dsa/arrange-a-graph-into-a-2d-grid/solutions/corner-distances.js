function constructGridLayout(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const bfs = (start) => {
        const dist = new Array(n).fill(-1);
        dist[start] = 0;
        const queue = [start];
        let head = 0;
        while (head < queue.length) {
            const x = queue[head++];
            for (const y of adj[x]) {
                if (dist[y] < 0) {
                    dist[y] = dist[x] + 1;
                    queue.push(y);
                }
            }
        }
        return dist;
    };

    const end = adj.findIndex((list) => list.length === 1);
    if (end >= 0) {
        const line = [];
        let prev = -1;
        let cur = end;
        for (;;) {
            line.push(cur);
            const next = adj[cur].find((w) => w !== prev);
            if (next === undefined) break;
            prev = cur;
            cur = next;
        }
        return [line];
    }

    const corner = adj.findIndex((list) => list.length === 2);
    const distA = bfs(corner);
    const farthest = Math.max(...distA);
    const total = farthest + 2;
    const diff = Math.round(Math.sqrt(total * total - 4 * n));
    const cols = (total + diff) / 2;
    const rows = n / cols;
    const other = adj.findIndex((list, v) => list.length === 2 && distA[v] === cols - 1);
    const distB = bfs(other);
    const grid = Array.from({ length: rows }, () => new Array(cols).fill(0));
    for (let v = 0; v < n; v++) {
        const col = (distA[v] - distB[v] + cols - 1) / 2;
        const row = distA[v] - col;
        grid[row][col] = v;
    }
    return grid;
}
