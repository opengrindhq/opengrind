function sumGoodPaths(n, edges) {
    const MOD = 1000000007;
    const adj = Array.from({length: n + 1}, () => []);
    for (const [u, v, t, w] of edges) {
        if (t === 1) {
            adj[u].push([v, w]);
            adj[v].push([u, w]);
        }
    }
    const seen = new Array(n + 1).fill(false);
    const parent = new Array(n + 1).fill(0);
    const parentWeight = new Array(n + 1).fill(0);
    const size = new Array(n + 1).fill(1);
    let total = 0;
    for (let start = 1; start <= n; start++) {
        if (seen[start]) continue;
        seen[start] = true;
        const order = [];
        const stack = [start];
        while (stack.length > 0) {
            const x = stack.pop();
            order.push(x);
            for (const [y, w] of adj[x]) {
                if (!seen[y]) {
                    seen[y] = true;
                    parent[y] = x;
                    parentWeight[y] = w;
                    stack.push(y);
                }
            }
        }
        const comp = order.length;
        for (let i = order.length - 1; i >= 1; i--) {
            const x = order[i];
            total = (total + parentWeight[x] * size[x] % MOD * (comp - size[x])) % MOD;
            size[parent[x]] += size[x];
        }
    }
    return total;
}
