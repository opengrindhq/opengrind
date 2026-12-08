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
    let best = [];
    for (let c = 0; c < n; c++) best.push(cost(c, 0));
    for (let t = 1; t < k; t++) {
        const nxt = new Array(n).fill(INF);
        for (let c = 0; c < n; c++) {
            let reach = INF;
            for (const p of adj[c]) reach = Math.min(reach, best[p]);
            if (reach < INF) nxt[c] = reach + cost(c, 3 * t);
        }
        best = nxt;
    }
    return Math.min(...best);
}
