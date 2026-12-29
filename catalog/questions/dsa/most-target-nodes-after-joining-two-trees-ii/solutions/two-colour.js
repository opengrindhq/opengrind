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
    // Joining i to a node of the second tree counts the group that node is not in. So join the smaller group.
    const bestGain = Math.max(sizes2[0], sizes2[1]);
    const answer = [];
    for (let i = 0; i < colour1.length; i++) {
        const own = sizes1[colour1[i]];
        answer.push(own + bestGain);
    }
    return answer;
}

// Gives each node group 0 or 1 so that every edge joins the two groups. Node 0 is in group 0.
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
