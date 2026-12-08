/**
 * @param {number[]} coins
 * @param {number[][]} edges
 * @return {number}
 */
function collectCoins(coins, edges) {
    const n = coins.length;
    if (!coins.includes(1)) return 0;
    const adj = Array.from({length: n}, () => []);
    const deg = new Array(n).fill(0);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
        deg[u]++;
        deg[v]++;
    }
    const alive = new Array(n).fill(true);
    const stack = [];
    for (let i = 0; i < n; i++) {
        if (deg[i] <= 1 && coins[i] === 0) stack.push(i);
    }
    while (stack.length) {
        const u = stack.pop();
        alive[u] = false;
        for (const v of adj[u]) {
            if (alive[v]) {
                deg[v]--;
                if (deg[v] === 1 && coins[v] === 0) stack.push(v);
            }
        }
    }
    let start = -1, count = 0;
    for (let i = 0; i < n; i++) {
        if (alive[i]) {
            if (start < 0) start = i;
            count++;
        }
    }
    const farthest = (src) => {
        const dist = new Map([[src, 0]]);
        const order = [src];
        for (let h = 0; h < order.length; h++) {
            const x = order[h];
            for (const y of adj[x]) {
                if (alive[y] && !dist.has(y)) {
                    dist.set(y, dist.get(x) + 1);
                    order.push(y);
                }
            }
        }
        const last = order[order.length - 1];
        return [last, dist.get(last)];
    };
    const [a] = farthest(start);
    const [, diameter] = farthest(a);
    return 2 * (count - 1) - diameter;
}
