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

    // size[u] is the number of nodes in the subtree under u.
    const size = new Array(n).fill(1);
    for (let i = n - 1; i >= 1; i--) {
        const u = order[i];
        size[parent[u]] += size[u];
    }

    const answer = new Array(n).fill(0);
    answer[0] = depth.reduce((total, d) => total + d, 0);
    for (let i = 1; i < n; i++) {
        const u = order[i];
        answer[u] = answer[parent[u]] + n - 2 * size[u];
    }
    return answer;
}
