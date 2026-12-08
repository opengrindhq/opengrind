function secondBestMst(n, edges) {
    const order = edges.map((_, i) => i).sort((a, b) => edges[a][2] - edges[b][2]);
    const parent = Array.from({length: n}, (_, i) => i);
    let mst = 0;
    const tree = Array.from({length: n}, () => []);
    const nonTree = [];
    for (const i of order) {
        const e = edges[i];
        let ru = e[0];
        while (parent[ru] !== ru) ru = parent[ru];
        let rv = e[1];
        while (parent[rv] !== rv) rv = parent[rv];
        if (ru !== rv) {
            parent[ru] = rv;
            mst += e[2];
            tree[e[0]].push([e[1], e[2]]);
            tree[e[1]].push([e[0], e[2]]);
        } else {
            nonTree.push(e);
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
        for (const [y, w] of tree[x]) {
            if (!seen[y]) {
                seen[y] = true;
                up[y] = x;
                pw[y] = w;
                depth[y] = depth[x] + 1;
                stack.push(y);
            }
        }
    }
    let best = -1;
    for (const [a, b, w] of nonTree) {
        let u = a, v = b, top1 = -1, top2 = -1;
        while (u !== v) {
            if (depth[u] < depth[v]) [u, v] = [v, u];
            const x = pw[u];
            if (x > top1) { top2 = top1; top1 = x; }
            else if (x < top1 && x > top2) top2 = x;
            u = up[u];
        }
        const drop = top1 < w ? top1 : top2;
        if (drop >= 0 && (best < 0 || w - drop < best)) best = w - drop;
    }
    return best < 0 ? -1 : mst + best;
}
