function minSecurityLevel(n, edges, u, v) {
    const adj = Array.from({ length: n }, () => []);
    for (const e of edges) adj[e[0]].push(e);
    const reachable = (clearance) => {
        const seen = new Array(n).fill(false);
        seen[u] = true;
        const queue = [u];
        let head = 0;
        while (head < queue.length) {
            const x = queue[head++];
            if (x === v) return true;
            for (const e of adj[x]) {
                if (e[2] < clearance && !seen[e[1]]) {
                    seen[e[1]] = true;
                    queue.push(e[1]);
                }
            }
        }
        return false;
    };
    const hi0 = 1000000001;
    if (!reachable(hi0)) return -1;
    let lo = 0, hi = hi0;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (reachable(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
