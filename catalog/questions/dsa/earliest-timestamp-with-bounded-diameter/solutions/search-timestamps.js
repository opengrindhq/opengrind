function earliestTime(n, edges, k) {
    const e = edges.slice().sort((x, y) => x[0] - y[0]);
    const good = (count) => {
        const adj = Array.from({length: n}, () => []);
        for (let i = 0; i < count; i++) {
            adj[e[i][1]].push(e[i][2]);
            adj[e[i][2]].push(e[i][1]);
        }
        for (let s = 0; s < n; s++) {
            const dist = new Array(n).fill(-1);
            const queue = [s];
            dist[s] = 0;
            for (let h = 0; h < queue.length; h++) {
                const u = queue[h];
                for (const v of adj[u]) {
                    if (dist[v] < 0) {
                        dist[v] = dist[u] + 1;
                        queue.push(v);
                    }
                }
            }
            if (queue.length < n || dist[queue[queue.length - 1]] > k) return false;
        }
        return true;
    };
    const m = e.length;
    if (!good(m)) return -1;
    let lo = 0, hi = m - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (good(mid + 1)) hi = mid;
        else lo = mid + 1;
    }
    return e[lo][0];
}
