/**
 * @param {number[][]} edges1
 * @param {number[][]} edges2
 * @return {number[]}
 */
function maxTargetNodes(edges1, edges2) {
    const colour1 = colourTree(edges1);
    const colour2 = colourTree(edges2);
    const sizes1 = [0, 0];
    const sizes2 = [0, 0];
    for (const c of colour1) sizes1[c]++;
    for (const c of colour2) sizes2[c]++;
    // Joining i to a node of the other tree counts that node's odd-distance class, so the larger class wins.
    const bestPartner = Math.max(sizes2[0], sizes2[1]);
    return colour1.map((c) => sizes1[c] + bestPartner);
}

// Colours each node 0 or 1 so that every edge joins two different colours. Node 0 gets colour 0.
function colourTree(edges) {
    const n = edges.length + 1;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const colour = new Array(n).fill(-1);
    colour[0] = 0;
    const queue = [0];
    for (let head = 0; head < queue.length; head++) {
        const v = queue[head];
        for (const u of adj[v]) {
            if (colour[u] < 0) {
                colour[u] = 1 - colour[v];
                queue.push(u);
            }
        }
    }
    return colour;
}
