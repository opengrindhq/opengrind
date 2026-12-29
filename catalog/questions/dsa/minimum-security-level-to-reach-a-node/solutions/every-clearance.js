function minSecurityLevel(n, edges, u, v) {
    const adj = Array.from({ length: n }, () => []);
    let highest = 0;
    for (const [a, b, level] of edges) {
        adj[a].push([b, level]);
        highest = Math.max(highest, level);
    }
    const reach = (limit) => {
        const seen = new Array(n).fill(false);
        seen[u] = true;
        const queue = [u];
        for (const x of queue) {
            for (const [y, level] of adj[x]) {
                if (level < limit && !seen[y]) {
                    seen[y] = true;
                    queue.push(y);
                }
            }
        }
        return queue;
    };
    let clearance = 0;
    while (clearance <= highest + 1) {
        const reached = reach(clearance);
        if (reached.includes(v)) return clearance;
        clearance++;
    }
    return -1;
}
