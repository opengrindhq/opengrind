/**
 * @param {number[]} edges
 * @return {number}
 */
function longestCycle(edges) {
    const n = edges.length;
    let best = -1;
    for (let start = 0; start < n; start++) {
        const stepOf = new Map(); // the step at which this walk reached each node
        let node = start;
        let step = 0;
        while (node !== -1 && !stepOf.has(node)) {
            stepOf.set(node, step);
            step++;
            node = edges[node];
        }
        if (node !== -1) {
            const first = stepOf.get(node); // when this walk first reached the node
            const loop = step - first;
            best = Math.max(best, loop);
        }
    }
    return best;
}
