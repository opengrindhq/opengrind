/**
 * @param {number[][]} edges
 * @param {number[]} patience
 * @return {number}
 */
function networkBecomesIdle(edges, patience) {
    const n = patience.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const dist = new Array(n).fill(-1);
    dist[0] = 0;
    const queue = [0];
    for (let head = 0; head < queue.length; head++) {
        const u = queue[head];
        for (const v of adj[u]) {
            if (dist[v] < 0) {
                dist[v] = dist[u] + 1;
                queue.push(v);
            }
        }
    }
    let idle = 0;
    for (let i = 1; i < n; i++) {
        const roundTrip = 2 * dist[i];
        // Sends go out at multiples of patience[i], strictly before the first reply lands.
        const resends = Math.floor((roundTrip - 1) / patience[i]);
        const lastSend = resends * patience[i];
        const done = lastSend + roundTrip;
        idle = Math.max(idle, done + 1);
    }
    return idle;
}
