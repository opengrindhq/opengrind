/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function eulerPath(n, edges) {
    const m = edges.length;
    const adj = Array.from({length: n}, () => []);
    const deg = new Array(n).fill(0);
    for (let i = 0; i < m; i++) {
        const [u, v] = edges[i];
        adj[u].push([v, i]);
        adj[v].push([u, i]);
        deg[u]++;
        deg[v]++;
    }
    const odd = [];
    for (let v = 0; v < n; v++) if (deg[v] % 2 === 1) odd.push(v);
    if (odd.length !== 0 && odd.length !== 2) return [-1];
    const start = odd.length === 0 ? edges[0][0] : odd[0];
    const used = new Array(m).fill(false);
    const ptr = new Array(n).fill(0);
    const pending = [start];
    const walk = [];
    while (pending.length > 0) {
        const v = pending[pending.length - 1];
        while (ptr[v] < adj[v].length && used[adj[v][ptr[v]][1]]) ptr[v]++;
        if (ptr[v] === adj[v].length) {
            walk.push(pending.pop());
        } else {
            const [w, i] = adj[v][ptr[v]];
            used[i] = true;
            pending.push(w);
        }
    }
    if (walk.length !== m + 1) return [-1];
    return walk.reverse();
}
