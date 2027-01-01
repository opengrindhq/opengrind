/**
 * @param {number[]} coins
 * @param {number[][]} edges
 * @return {number}
 */
function collectTheCoins(coins, edges) {
    const n = coins.length;
    if (coins.every((c) => c === 0)) return 0;
    const adj = Array.from({ length: n }, () => []);
    const deg = new Array(n).fill(0);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
        deg[a]++;
        deg[b]++;
    }
    const removed = new Array(n).fill(false);
    let remaining = n;
    // Strip leaves that hold no coin, again and again, until every leaf holds one.
    const leaves = [];
    for (let v = 0; v < n; v++) {
        if (deg[v] === 1 && coins[v] === 0) leaves.push(v);
    }
    let waiting = leaves.length;
    while (waiting > 0) {
        const v = leaves.pop();
        removed[v] = true;
        remaining--;
        for (const u of adj[v]) {
            if (!removed[u]) {
                deg[u]--;
                if (deg[u] === 1 && coins[u] === 0) leaves.push(u);
            }
        }
        waiting = leaves.length;
    }
    // Two more layers of leaves can go: their coins are collected from reach = 1, then 2 edges away.
    let layer = [];
    for (let v = 0; v < n; v++) {
        if (!removed[v] && deg[v] <= 1) layer.push(v);
    }
    for (let reach = 1; reach <= 2; reach++) {
        const next = [];
        for (const v of layer) {
            removed[v] = true;
            remaining--;
            for (const u of adj[v]) {
                if (!removed[u]) {
                    deg[u]--;
                    if (deg[u] === 1) next.push(u);
                }
            }
        }
        layer = next;
    }
    const edgesLeft = Math.max(0, remaining - 1);
    return 2 * edgesLeft;
}
