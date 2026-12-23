/**
 * @param {number} n
 * @param {number[][]} roads
 * @return {number}
 */
function countPaths(n, roads) {
    const MOD = 1000000007;
    const INF = Infinity;
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, t] of roads) {
        adj[u].push([v, t]);
        adj[v].push([u, t]);
    }

    let best = INF;
    let ways = 0;
    const visited = new Array(n).fill(false);

    const walk = (node, time) => {
        if (node === n - 1) {
            const total = time; // the minutes this whole route takes
            if (total < best) {
                best = total;
                ways = 1;
            } else if (total === best) {
                ways++;
            }
            return;
        }
        for (const [nxt, t] of adj[node]) {
            if (!visited[nxt]) {
                visited[nxt] = true;
                walk(nxt, time + t);
                visited[nxt] = false;
            }
        }
    };

    visited[0] = true;
    walk(0, 0);
    return ways % MOD;
}
