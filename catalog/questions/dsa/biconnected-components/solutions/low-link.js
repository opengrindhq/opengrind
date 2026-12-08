function countBiconnected(n, edges) {
    const adj = Array.from({length: n + 1}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const disc = new Array(n + 1).fill(0);
    const low = new Array(n + 1).fill(0);
    let timer = 0, blocks = 0;
    function dfs(u, parent) {
        disc[u] = low[u] = ++timer;
        for (const v of adj[u]) {
            if (v === parent) continue;
            if (disc[v] === 0) {
                dfs(v, u);
                low[u] = Math.min(low[u], low[v]);
                if (low[v] >= disc[u]) blocks++;
            } else {
                low[u] = Math.min(low[u], disc[v]);
            }
        }
    }
    for (let s = 1; s <= n; s++) {
        if (disc[s] === 0 && adj[s].length > 0) dfs(s, 0);
    }
    return blocks;
}
