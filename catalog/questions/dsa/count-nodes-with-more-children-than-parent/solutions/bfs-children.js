function countNodes(n, edges) {
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const queue = [0];
    seen[0] = true;
    for (let i = 0; i < queue.length; i++) {
        const u = queue[i];
        for (const v of adj[u]) {
            if (!seen[v]) {
                seen[v] = true;
                parent[v] = u;
                queue.push(v);
            }
        }
    }
    const children = new Array(n).fill(0);
    for (let v = 1; v < n; v++) children[parent[v]]++;
    let count = 0;
    for (let v = 1; v < n; v++) {
        const mine = children[v];
        const above = children[parent[v]];
        if (mine > above) count++;
    }
    return count;
}
