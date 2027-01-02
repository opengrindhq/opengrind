function minMismatches(codes, roads, target) {
    const n = codes.length;
    const k = Math.floor(target.length / 3);
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of roads) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const INF = 1000000000;
    const cost = (city, start) => {
        let c = 0;
        for (let i = 0; i < 3; i++) if (codes[city][i] !== target[start + i]) c++;
        return c;
    };
    // first[c]: letters city c gets wrong in the first block.
    const first = [];
    for (let c = 0; c < n; c++) first.push(cost(c, 0));
    let best = first;
    for (let t = 1; t < k; t++) {
        const nxt = new Array(n).fill(INF);
        for (let c = 0; c < n; c++) {
            // The smallest count among the cities the walk can come from.
            let reach = INF;
            for (const p of adj[c]) reach = Math.min(reach, best[p]);
            if (reach < INF) {
                const wrong = cost(c, 3 * t);
                nxt[c] = reach + wrong;
            }
        }
        best = nxt;
    }
    return Math.min(...best);
}
