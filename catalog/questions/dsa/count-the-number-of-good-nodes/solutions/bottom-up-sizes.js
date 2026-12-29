/**
 * @param {number[][]} edges
 * @return {number}
 */
function countGoodNodes(edges) {
    const n = edges.length + 1;
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }

    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const order = [];
    const todo = [0];
    while (todo.length > 0) {
        const node = todo.pop();
        order.push(node);
        for (const nxt of adj[node]) {
            if (!seen[nxt]) {
                seen[nxt] = true;
                parent[nxt] = node;
                todo.push(nxt);
            }
        }
    }

    const size = new Array(n).fill(1);
    for (let i = n - 1; i >= 0; i--) {
        const node = order[i];
        const above = parent[node];
        if (above >= 0) size[above] += size[node];
    }

    let good = 0;
    for (let node = 0; node < n; node++) {
        let first = -1;
        let ok = true;
        for (const c of adj[node]) {
            if (c === parent[node]) continue;
            if (first < 0) {
                first = size[c];
            } else if (size[c] !== first) {
                ok = false;
                break;
            }
        }
        if (ok) good++;
    }
    return good;
}
