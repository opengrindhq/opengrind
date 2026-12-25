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
    // Outward from node 0, so every node knows its parent.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [0];
    seen[0] = true;
    for (let head = 0; head < order.length; head++) {
        const v = order[head];
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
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
    let best = null;
    for (let leaf = 1; leaf < n; leaf++) {
        if (adj[leaf].length !== 1) {
            continue;
        }
        // Climb from the leaf to node 0, then add Alice's shares in the order she walks.
        const path = [];
        for (let u = leaf; u !== -1; u = parent[u]) {
            path.push(u);
        }
        path.reverse();
        let income = 0;
        for (let aliceTime = 0; aliceTime < path.length; aliceTime++) {
            v = path[aliceTime];
            let share = 0;
            if (bobTime[v] === -1 || aliceTime < bobTime[v]) {
                share = amount[v];
            } else if (aliceTime === bobTime[v]) {
                share = amount[v] / 2;
            }
            income += share;
        }
        best = best === null ? income : Math.max(best, income);
    }
    return best;
}
