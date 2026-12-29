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
    let lo = 0, hi = highest + 1;
    if (!reach(hi).includes(v)) return -1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const reached = reach(mid);
        if (reached.includes(v)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
