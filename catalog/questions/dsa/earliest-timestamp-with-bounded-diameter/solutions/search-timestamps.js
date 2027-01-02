// The greatest distance between two users, or n if someone can't be reached.
// Stops at the first distance over k.
function greatestDistance(n, made, k) {
    const adj = Array.from({length: n}, () => []);
    for (const [, a, b] of made) {
        adj[a].push(b);
        adj[b].push(a);
    }
    let longest = 0;
    for (let s = 0; s < n; s++) {
        const dist = new Array(n).fill(-1);
        dist[s] = 0;
        let ring = [s];
        let far = 0;
        let missing = n - 1;
        while (true) {
            const next = [];
            for (const u of ring) {
                for (const v of adj[u]) {
                    if (dist[v] < 0) {
                        dist[v] = far + 1;
                        next.push(v);
                    }
                }
            }
            if (next.length === 0) break;
            far++;
            missing -= next.length;
            ring = next;
        }
        if (missing > 0) return n;
        if (far > k) return far;
        longest = Math.max(longest, far);
    }
    return longest;
}

function earliestTime(n, edges, k) {
    edges = edges.slice().sort((x, y) => x[0] - y[0]);
    let made = edges;
    let longest = greatestDistance(n, made, k);
    if (longest > k) return -1;
    let lo = 0, hi = edges.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        made = edges.slice(0, mid + 1);
        longest = greatestDistance(n, made, k);
        if (longest <= k) hi = mid;
        else lo = mid + 1;
    }
    return edges[lo][0];
}
