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
        const below = total[v];
        // Each list has one entry for every number of halvings d above v.
        const left = new Array(LEVELS).fill(0);
        const first = new Array(LEVELS).fill(0);
        const second = new Array(LEVELS).fill(0);
        const best = new Array(LEVELS).fill(0);
        for (let d = 0; d < LEVELS; d++) {
            left[d] = coins[v] >> d;
            first[d] = left[d] - k + below[d];
            second[d] = (left[d] >> 1) + below[Math.min(d + 1, LEVELS - 1)];
            best[d] = Math.max(first[d], second[d]);
        }
        if (v === 0) answer = best[0];
        if (parent[v] >= 0) {
            const up = total[parent[v]];
            for (let d = 0; d < LEVELS; d++) up[d] += best[d];
        }
    }
    return answer;
}
