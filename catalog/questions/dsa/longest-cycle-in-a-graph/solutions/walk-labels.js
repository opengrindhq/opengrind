/**
 * @param {number[]} edges
 * @return {number}
 */
function longestCycle(edges) {
    const n = edges.length;
    const walkOf = new Array(n).fill(-1);
    const stepOf = new Array(n).fill(0);
    let best = -1;
    for (let start = 0; start < n; start++) {
        if (walkOf[start] !== -1) continue;
        let node = start;
        let step = 0;
        while (node !== -1 && walkOf[node] === -1) {
            walkOf[node] = start;
            stepOf[node] = step;
            step++;
            node = edges[node];
        }
        if (node !== -1 && walkOf[node] === start) {
            const first = stepOf[node]; // when this walk first reached the node
            const loop = step - first;
            best = Math.max(best, loop);
        }
    }
    return best;
}
