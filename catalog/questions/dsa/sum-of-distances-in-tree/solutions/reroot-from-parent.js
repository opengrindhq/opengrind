/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function sumOfDistancesInTree(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }

    // Walk the tree from node 0, level by level, so no recursion is needed.
    const parent = new Array(n).fill(-1);
    const depth = new Array(n).fill(0);
    const seen = new Array(n).fill(false);
    const order = [0];
    seen[0] = true;
    for (let i = 0; i < order.length; i++) {
        const u = order[i];
        for (const v of adj[u]) {
            if (!seen[v]) {
                seen[v] = true;
                parent[v] = u;
                depth[v] = depth[u] + 1;
                order.push(v);
            }
        }
    }

    // size[u] counts u and every node below it. Going backwards, u is complete before it is added to its parent.
    const size = new Array(n).fill(1);
    for (let i = n - 1; i >= 1; i--) {
        const u = order[i];
        const p = parent[u];
        size[p] += size[u];
    }

    const answer = new Array(n).fill(0);
    answer[0] = depth.reduce((total, d) => total + d, 0);
    for (let i = 1; i < n; i++) {
        const u = order[i];
        // Crossing the edge from p to u brings u's side one step closer and takes every other node one step further.
        const p = parent[u];
        const closer = size[u];
        const further = n - closer;
        answer[u] = answer[p] + further - closer;
    }
    return answer;
}
