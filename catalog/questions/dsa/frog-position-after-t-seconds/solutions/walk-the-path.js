/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number} t
 * @param {number} target
 * @return {number}
 */
function frogPosition(n, edges, t, target) {
    const adj = Array.from({ length: n + 1 }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Root the tree at vertex 1 and record each vertex's parent.
    const parent = new Array(n + 1).fill(-1);
    const seen = new Array(n + 1).fill(false);
    seen[1] = true;
    const todo = [1];
    while (todo.length > 0) {
        const v = todo.pop();
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                todo.push(w);
            }
        }
    }
    const path = [];
    for (let v = target; v !== -1; v = parent[v]) path.push(v);
    path.reverse();
    const dist = path.length - 1;
    if (dist > t) return 0;
    const choices = (u) => adj[u].length - (u === 1 ? 0 : 1);
    let prob = 1;
    for (let i = 0; i < dist; i++) prob /= choices(path[i]);
    if (dist === t || choices(target) === 0) return prob;
    return 0;
}
