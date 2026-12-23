/**
 * @param {number[][]} graph
 * @return {number[]}
 */
function eventualSafeNodes(graph) {
    const n = graph.length;
    // incoming[v] lists the nodes with an arrow to v. pending[u] counts the arrows out of u
    // that still lead to nodes not yet known to be safe.
    const incoming = Array.from({length: n}, () => []);
    const pending = new Array(n).fill(0);
    for (let u = 0; u < n; u++) {
        pending[u] = graph[u].length;
        for (const target of graph[u]) incoming[target].push(u);
    }
    const ready = [];
    for (let u = 0; u < n; u++) {
        if (pending[u] === 0) ready.push(u);
    }
    const safe = new Array(n).fill(false);
    for (let head = 0; head < ready.length; head++) {
        const v = ready[head];
        safe[v] = true;
        for (const u of incoming[v]) {
            pending[u]--;
            if (pending[u] === 0) ready.push(u);
        }
    }
    const result = [];
    for (let u = 0; u < n; u++) {
        if (safe[u]) result.push(u);
    }
    return result;
}
