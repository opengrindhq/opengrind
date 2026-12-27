function minimumVertexCover(n, edges) {
    const adj = new Array(n + 1).fill(0); // bit u of adj[v] is 1 when an edge joins u and v
    for (const [a, b] of edges) {
        adj[a] |= 1 << b;
        adj[b] |= 1 << a;
    }
    const nodesIn = (mask) => {
        const nodes = [];
        for (let v = 1; v <= n; v++) if ((mask >> v) & 1) nodes.push(v);
        return nodes;
    };
    const popcount = (x) => {
        let c = 0;
        while (x) { x &= x - 1; c++; }
        return c;
    };
    // The fewest nodes that cover every edge with both ends in mask.
    const solve = (mask) => {
        const left = nodesIn(mask);
        let busiest = 0, most = 0;
        for (const v of left) {
            const ends = adj[v] & mask;
            const count = popcount(ends);
            if (count === 1) {
                // A node with one edge left: its neighbour is always in some smallest cover.
                const take = nodesIn(ends);
                return take.length + solve(mask & ~ends);
            }
            if (count > most) { busiest = v; most = count; }
        }
        if (most === 0) return 0;
        const rest = mask & ~(1 << busiest);
        let take = [busiest];
        const ifIn = take.length + solve(rest);
        const ends = adj[busiest] & mask;
        take = nodesIn(ends);
        const ifOut = take.length + solve(rest & ~ends);
        const fewest = Math.min(ifIn, ifOut);
        return fewest;
    };
    return solve((1 << (n + 1)) - 2);
}
