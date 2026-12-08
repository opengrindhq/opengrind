function collectBalls(colours, edges, start, finish) {
    const n = colours.length;
    const own = [];
    for (let i = 0; i < n; i++) own.push(colours[i] === 'R' ? 1 : (colours[i] === 'G' ? 2 : 4));
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [finish];
    seen[finish] = true;
    for (let h = 0; h < order.length; h++) {
        const v = order[h];
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                order.push(w);
            }
        }
    }
    const onRoute = new Array(n).fill(false);
    for (let v = start; ; v = parent[v]) {
        onRoute[v] = true;
        if (v === finish) break;
    }
    const INF = 1000000000;
    const best = new Array(n);
    for (let idx = n - 1; idx >= 0; idx--) {
        const v = order[idx];
        let cur = new Array(8).fill(INF);
        cur[own[v]] = 0;
        for (const c of adj[v]) {
            if (c === parent[v]) continue;
            const options = [];
            if (onRoute[c]) {
                for (let m = 0; m < 8; m++) if (best[c][m] < INF) options.push([m, 1 + best[c][m]]);
            } else {
                options.push([0, 0]);
                for (let m = 0; m < 8; m++) if (best[c][m] < INF) options.push([m, 2 + best[c][m]]);
            }
            const nw = new Array(8).fill(INF);
            for (let a = 0; a < 8; a++) {
                if (cur[a] >= INF) continue;
                for (const [m, cost] of options) {
                    const t = a | m;
                    if (cur[a] + cost < nw[t]) nw[t] = cur[a] + cost;
                }
            }
            cur = nw;
        }
        best[v] = cur;
    }
    const walk = best[finish][7];
    return walk >= INF ? -1 : 3 + walk;
}
