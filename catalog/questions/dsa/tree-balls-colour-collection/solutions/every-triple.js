function collectBalls(colours, edges, start, finish) {
    const n = colours.length;
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }

    // Root the tree at finish: parent[v] is the next step towards finish.
    const parent = new Array(n).fill(-1);
    const order = [finish];
    for (const v of order) {
        for (const w of adj[v]) {
            if (w !== parent[v]) {
                parent[w] = v;
                order.push(w);
            }
        }
    }

    const onRoute = new Array(n).fill(false);
    let route = -1;
    for (let v = start; v !== -1; v = parent[v]) {
        onRoute[v] = true;
        route++;
    }

    // detour[v]: the nodes from v up to the route, the route's own node left out.
    const detour = Array.from({length: n}, () => new Set());
    for (const v of order) {
        if (!onRoute[v]) detour[v] = new Set([...detour[parent[v]], v]);
    }

    const reds = [], greens = [], blues = [];
    for (let v = 0; v < n; v++) {
        if (colours[v] === 'R') reds.push(v);
        else if (colours[v] === 'G') greens.push(v);
        else blues.push(v);
    }
    let best = Infinity;
    for (const red of reds) {
        for (const green of greens) {
            for (const blue of blues) {
                const aside = new Set([...detour[red], ...detour[green], ...detour[blue]]);
                const side = aside.size;  // one side edge above each of these nodes
                const walk = route + 2 * side;
                best = Math.min(best, walk);
            }
        }
    }
    return best === Infinity ? -1 : best + 3;
}
