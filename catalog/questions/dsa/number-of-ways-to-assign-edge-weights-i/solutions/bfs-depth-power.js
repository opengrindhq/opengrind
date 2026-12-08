/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function countOddWeightWays(n, edges) {
    const MOD = 1000000007n;
    const adj = Array.from({length: n + 1}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const depth = new Array(n + 1).fill(-1);
    depth[1] = 0;
    const queue = [1];
    let deepest = 0;
    for (let i = 0; i < queue.length; i++) {
        const node = queue[i];
        deepest = Math.max(deepest, depth[node]);
        for (const nxt of adj[node]) {
            if (depth[nxt] < 0) {
                depth[nxt] = depth[node] + 1;
                queue.push(nxt);
            }
        }
    }
    let ans = 1n, base = 2n, steps = BigInt(deepest - 1);
    while (steps > 0n) {
        if (steps & 1n) ans = ans * base % MOD;
        base = base * base % MOD;
        steps >>= 1n;
    }
    return Number(ans);
}
