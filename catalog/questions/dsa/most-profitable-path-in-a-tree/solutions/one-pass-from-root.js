/**
 * @param {number[][]} edges
 * @param {number} bob
 * @param {number[]} amount
 * @return {number}
 */
function mostProfitablePath(edges, bob, amount) {
    const n = amount.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Breadth-first from node 0: Alice reaches each node after depth[v] seconds.
    const parent = new Array(n).fill(-1);
    const depth = new Array(n).fill(0);
    const seen = new Array(n).fill(false);
    const order = [0];
    seen[0] = true;
    for (let head = 0; head < order.length; head++) {
        const v = order[head];
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                depth[w] = depth[v] + 1;
                order.push(w);
            }
        }
    }
    // Bob's time at each node on his walk to node 0. Other nodes never see him.
    const bobTime = new Array(n).fill(-1);
    let v = bob;
    let t = 0;
    bobTime[v] = t;
    while (v !== 0) {
        v = parent[v];
        t++;
        bobTime[v] = t;
    }
    const income = new Array(n).fill(0);
    let best = null;
    for (const u of order) {
        let share;
        if (bobTime[u] === -1 || depth[u] < bobTime[u]) {
            share = amount[u];
        } else if (depth[u] === bobTime[u]) {
            share = amount[u] / 2;
        } else {
            share = 0;
        }
        const above = parent[u] === -1 ? 0 : income[parent[u]];
        income[u] = above + share;
        if (u !== 0 && adj[u].length === 1 && (best === null || income[u] > best)) {
            best = income[u];
        }
    }
    return best;
}
