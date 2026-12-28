function collectBalls(colours, edges, start, finish) {
    const n = colours.length;
    const bit = {R: 1, G: 2, B: 4};
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }

    // Root the tree at finish: parent[v] is the next step towards finish.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [finish];
    seen[finish] = true;
    for (const v of order) {
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                order.push(w);
            }
        }
    }

    // The route from start up to finish: its edges are walked once.
    const onRoute = new Array(n).fill(false);
    for (let v = start; v !== -1; v = parent[v]) onRoute[v] = true;

    // best[v][s]: fewest edges walked inside v's branch to collect exactly the colour set s.
    // At first a branch is only its top node, whose colour takes no walking.
    const best = Array.from({length: n}, () => new Array(8).fill(Infinity));
    for (let v = 0; v < n; v++) best[v][bit[colours[v]]] = 0;

    // Join every branch into its parent's, from the bottom up.
    for (let i = n - 1; i > 0; i--) {
        const c = order[i];
        const v = parent[c];
        let step, joined;
        if (onRoute[c]) {
            step = 1;
            joined = new Array(8).fill(Infinity);  // the route has to be walked
        } else {
            step = 2;
            joined = best[v].slice();              // a side branch may be skipped
        }
        for (let have = 0; have < 8; have++) {
            if (best[v][have] === Infinity) continue;
            for (let more = 0; more < 8; more++) {
                const walk = best[v][have] + step + best[c][more];
                if (walk < joined[have | more]) joined[have | more] = walk;
            }
        }
        best[v] = joined;
    }

    const walk = best[finish][7];
    return walk === Infinity ? -1 : walk + 3;
}
