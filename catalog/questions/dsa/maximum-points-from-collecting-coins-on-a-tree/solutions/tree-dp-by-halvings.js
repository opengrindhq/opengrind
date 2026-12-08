function maximumPoints(edges, coins, k) {
    const n = coins.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    seen[0] = true;
    const stack = [0];
    while (stack.length) {
        const v = stack.pop();
        order.push(v);
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                stack.push(w);
            }
        }
    }

    // Coins are at most 10^4 < 2^14, so after 14 halvings a node holds nothing and the cap is exact.
    const LEVELS = 15;
    const total = Array.from({ length: n }, () => new Array(LEVELS).fill(0));
    let answer = 0;
    for (let i = n - 1; i >= 0; i--) {
        const v = order[i];
        const row = new Array(LEVELS).fill(0);
        for (let d = 0; d < LEVELS; d++) {
            const cur = coins[v] >> d;
            const keep = cur - k + total[v][d];
            const halve = (cur >> 1) + total[v][Math.min(d + 1, LEVELS - 1)];
            row[d] = Math.max(keep, halve);
        }
        if (v === 0) answer = row[0];
        if (parent[v] >= 0) {
            for (let d = 0; d < LEVELS; d++) total[parent[v]][d] += row[d];
        }
    }
    return answer;
}
