/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {number[]} price
 * @param {number[][]} trips
 * @return {number}
 */
function minimumTotalPrice(n, edges, price, trips) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // How many trips pass through each node, both ends included.
    const count = new Array(n).fill(0);
    for (const [start, end] of trips) {
        const back = new Array(n).fill(-2);  // -2: not reached yet; -1: the start
        back[start] = -1;
        const queue = [start];
        for (let h = 0; h < queue.length; h++) {
            const u = queue[h];
            for (const w of adj[u]) {
                if (back[w] === -2) {
                    back[w] = u;
                    queue.push(w);
                }
            }
        }
        for (let v = end; v !== -1; v = back[v]) count[v]++;
    }
    // Root the tree at 0 and visit children before parents.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    const stack = [0];
    seen[0] = true;
    while (stack.length > 0) {
        const u = stack.pop();
        order.push(u);
        for (const w of adj[u]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = u;
                stack.push(w);
            }
        }
    }
    // keep[u]: least total for u's subtree when u is not halved. halved[u]: the same when u is halved.
    const keep = new Array(n).fill(0);
    const halved = new Array(n).fill(0);
    for (let i = order.length - 1; i >= 0; i--) {
        const u = order[i];
        keep[u] = count[u] * price[u];
        halved[u] = (count[u] * price[u]) / 2;
        for (const w of adj[u]) {
            if (w !== parent[u]) {
                keep[u] += Math.min(keep[w], halved[w]);
                halved[u] += keep[w];
            }
        }
    }
    return Math.min(keep[0], halved[0]);
}
