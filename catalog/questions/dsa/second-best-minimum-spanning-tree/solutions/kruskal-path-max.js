function secondBestMst(n, edges) {
    const order = edges.map((_, i) => i).sort((a, b) => edges[a][2] - edges[b][2]);
    const parent = Array.from({length: n}, (_, i) => i);
    let mst = 0;
    const tree = Array.from({length: n}, () => []);
    const nonTree = [];
    for (const i of order) {
        const [u, v, w] = edges[i];
        let ru = u, rv = v;
        while (parent[ru] !== ru) ru = parent[ru];
        while (parent[rv] !== rv) rv = parent[rv];
        if (ru !== rv) {
            parent[ru] = rv;
            mst += w;
            tree[u].push([v, w]);
            tree[v].push([u, w]);
        } else {
            nonTree.push([u, v, w]);
        }
    }
    const up = new Array(n).fill(-1);
    const pw = new Array(n).fill(0);
    const depth = new Array(n).fill(0);
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const stack = [0];
    while (stack.length) {
        const x = stack.pop();
        for (const [y, weight] of tree[x]) {
            if (!seen[y]) {
                seen[y] = true;
                up[y] = x;
                pw[y] = weight;
                depth[y] = depth[x] + 1;
                stack.push(y);
            }
        }
    }
    let best = -1;
    for (const [a, b, added] of nonTree) {
        let p = a, q = b, heaviest = -1, lighter = -1;
        while (p !== q) {
            if (depth[p] < depth[q]) [p, q] = [q, p];
            const climber = p;
            const passed = pw[climber];
            if (passed > heaviest) {
                lighter = heaviest;
                heaviest = passed;
            } else if (passed < heaviest && passed > lighter) {
                lighter = passed;
            }
            p = up[climber];
        }
        const dropped = heaviest < added ? heaviest : lighter;
        if (dropped >= 0) {
            const price = added - dropped;
            if (best < 0 || price < best) best = price;
        }
    }
    return best < 0 ? -1 : mst + best;
}
