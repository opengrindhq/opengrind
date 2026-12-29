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

    // Walk down from the root, recording each node's parent.
    const parent = new Array(n).fill(-1);
    const todo = [0];
    while (todo.length > 0) {
        const cur = todo.pop();
        for (const nxt of adj[cur]) {
            if (nxt !== parent[cur]) {
                parent[nxt] = cur;
                todo.push(nxt);
            }
        }
    }

    let good = 0;
    for (let node = 0; node < n; node++) {
        // Walk down each child branch and count its nodes. `below` lists every node walked for this one.
        const below = [];
        const sizes = [];
        for (const child of adj[node]) {
            if (child === parent[node]) continue;
            const branch = [child];
            for (const cur of branch) {
                for (const nxt of adj[cur]) {
                    if (nxt !== parent[cur]) branch.push(nxt);
                }
            }
            for (const cur of branch) below.push(cur);
            sizes.push(branch.length);
        }
        if (sizes.every((size) => size === sizes[0])) good++;
    }
    return good;
}
