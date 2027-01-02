/**
 * @param {number[][]} edges
 * @param {number[]} nums
 * @return {number[]}
 */
function longestSpecialPath(edges, nums) {
    const n = nums.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, length] of edges) {
        adj[u].push([v, length]);
        adj[v].push([u, length]);
    }
    const parent = new Array(n).fill(-1);
    const dist = new Array(n).fill(0);  // length from the root down to the node
    const order = [0];
    for (const v of order) {
        for (const [u, length] of adj[v]) {
            if (u !== parent[v]) {
                parent[u] = v;
                dist[u] = dist[v] + length;
                order.push(u);
            }
        }
    }

    let bestLen = 0, bestNodes = 1;
    for (let v = 0; v < n; v++) {
        const counts = new Map();
        let twice = 0;  // how many values this walk has met twice
        const path = [];  // the nodes of the longest special path ending at v, from v up
        let node = v;
        while (node !== -1) {
            const value = nums[node];
            const count = (counts.get(value) || 0) + 1;
            counts.set(value, count);
            if (count === 2) twice++;
            if (count === 3 || twice === 2) break;
            path.push(node);
            node = parent[node];
        }
        const top = path[path.length - 1];
        const length = dist[v] - dist[top];
        const nodes = path.length;
        if (length > bestLen || (length === bestLen && nodes < bestNodes)) {
            bestLen = length;
            bestNodes = nodes;
        }
    }
    return [bestLen, bestNodes];
}
