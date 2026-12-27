function countBiconnected(n, edges) {
    const adj = Array.from({length: n + 1}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const disc = new Array(n + 1).fill(0);
    const low = new Array(n + 1).fill(0);
    let timer = 0, count = 0;
    function dfs(u, parent) {
        disc[u] = low[u] = ++timer;
        for (const v of adj[u]) {
            if (v === parent) continue;
            if (disc[v] === 0) {
                dfs(v, u);
                low[u] = Math.min(low[u], low[v]);
                if (low[v] >= disc[u]) count++;
            } else {
                low[u] = Math.min(low[u], disc[v]);
            }
        }
    }
    for (let s = 1; s <= n; s++) {
        if (disc[s] === 0 && adj[s].length > 0) dfs(s, 0);
    }
    return count;
}
