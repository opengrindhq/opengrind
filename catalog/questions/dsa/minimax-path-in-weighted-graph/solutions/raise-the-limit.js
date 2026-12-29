function minMaxPath(n, edges, source, target) {
    const ordered = [...edges].sort((p, q) => p[2] - q[2]);
    for (let k = 0; k < ordered.length; k++) {
        const limit = ordered[k][2];
        // Search again from the source, over the edges up to this one in weight order.
        const neighbours = Array.from({length: n}, () => []);
        for (const [u, v] of ordered.slice(0, k + 1)) {
            neighbours[u].push(v);
            neighbours[v].push(u);
        }
        const seen = new Array(n).fill(false);
        seen[source] = true;
        const queue = [source];
        for (const u of queue) {
            for (const v of neighbours[u]) {
                if (!seen[v]) {
                    seen[v] = true;
                    queue.push(v);
                }
            }
        }
        if (seen[target]) return limit;
    }
    return -1;
}
