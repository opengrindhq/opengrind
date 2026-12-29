/**
 * @param {number[]} coins
 * @param {number[][]} edges
 * @return {number}
 */
function collectCoins(coins, edges) {
    const n = coins.length;
    if (!coins.includes(1)) return 0;
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const links = adj.map((neighbours) => neighbours.length);
    const kept = new Array(n).fill(true);
    const stack = [];
    for (let node = 0; node < n; node++) {
        if (links[node] === 1 && coins[node] === 0) stack.push(node);
    }
    while (stack.length) {
        const leaf = stack.pop();
        kept[leaf] = false;
        for (const near of adj[leaf]) {
            if (kept[near]) {
                links[near]--;
                if (links[near] === 1 && coins[near] === 0) stack.push(near);
            }
        }
    }
    // What is left is the smallest connected part that holds every coin.
    const edgesLeft = kept.filter(Boolean).length - 1;
    const farthest = (start) => {
        const dist = new Array(n).fill(-1);
        dist[start] = 0;
        const queue = [start];
        let far = start;
        for (let head = 0; head < queue.length; head++) {
            const node = queue[head];
            far = node;  // nearest nodes come first, so the last one taken is a farthest
            for (const near of adj[node]) {
                if (kept[near] && dist[near] < 0) {
                    dist[near] = dist[node] + 1;
                    queue.push(near);
                }
            }
        }
        return [far, dist[far]];
    };
    const [end] = farthest(kept.indexOf(true));
    const [, diameter] = farthest(end);
    return 2 * edgesLeft - diameter;
}
