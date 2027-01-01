function alternatingPathQueries(heights, edges, queries) {
    const n = heights.length;
    const adj = Array.from({length: n}, () => []);
    for (let i = 0; i < edges.length; i += 2) {
        adj[edges[i]].push(edges[i + 1]);
        adj[edges[i + 1]].push(edges[i]);
    }

    // Root the tree at city 0. order lists every parent before its children.
    const parent = new Array(n).fill(-1);
    const depth = new Array(n).fill(0);
    const order = [0];
    for (const v of order) {
        for (const w of adj[v]) {
            if (w !== parent[v]) {
                parent[w] = v;
                depth[w] = depth[v] + 1;
                order.push(w);
            }
        }
    }

    // size: cities in this part of the tree. heavy: the child with the largest part.
    const size = new Array(n).fill(1);
    const heavy = new Array(n).fill(-1);
    for (let k = n - 1; k > 0; k--) {
        const v = order[k], p = parent[v];
        size[p] += size[v];
        if (heavy[p] === -1 || size[v] > size[heavy[p]]) heavy[p] = v;
    }

    // A chain starts at the root and at every child that isn't the heavy one.
    // Lay the chains out one after the other on a line, so part of a chain is a range of positions.
    const tops = order.filter((v) => v === 0 || heavy[parent[v]] !== v);
    const head = new Array(n).fill(-1);
    const pos = new Array(n).fill(-1);
    const line = [];
    for (const top of tops) {
        for (let u = top; u !== -1; u = heavy[u]) {
            head[u] = top;
            pos[u] = line.length;
            line.push(u);
        }
    }

    // What a stretch keeps. A step is 1 for up, -1 for down and 0 for none. null is the empty stretch.
    const single = (height) => ({ok: true, firstHeight: height, lastHeight: height, firstStep: 0, lastStep: 0});

    function merge(p, q) {
        if (p === null || q === null) return p || q;
        // The only new step is from p's last height to q's first.
        const step = Math.sign(q.firstHeight - p.lastHeight);
        return {
            ok: p.ok && q.ok && step !== 0 && step !== p.lastStep && step !== q.firstStep,
            firstHeight: p.firstHeight,
            lastHeight: q.lastHeight,
            firstStep: p.firstStep || step,
            lastStep: q.lastStep || step
        };
    }

    // The same stretch read from its other end.
    const flip = (p) => ({
        ok: p.ok, firstHeight: p.lastHeight, lastHeight: p.firstHeight, firstStep: -p.lastStep, lastStep: -p.firstStep
    });

    // A segment tree over the line: the children of a node are 2 * node and 2 * node + 1, the leaves start at leaves.
    let leaves = 1;
    while (leaves < n) leaves *= 2;
    const tree = new Array(2 * leaves).fill(null);
    for (let i = 0; i < n; i++) tree[leaves + i] = single(heights[line[i]]);
    for (let node = leaves - 1; node > 0; node--) tree[node] = merge(tree[2 * node], tree[2 * node + 1]);

    // Join the few nodes that exactly cover positions low to high, in order.
    function read(low, high) {
        let front = null, back = null;
        let i = low + leaves, j = high + leaves + 1;
        while (i < j) {
            if (i % 2 === 1) front = merge(front, tree[i++]);
            if (j % 2 === 1) back = merge(tree[--j], back);
            i = i >> 1;
            j = j >> 1;
        }
        return merge(front, back);
    }

    function pathOk(a, b) {
        let left = null, right = null;
        while (head[a] !== head[b]) {
            // Take the chain whose head is deeper, up to its head, then step to the head's parent.
            if (depth[head[a]] >= depth[head[b]]) {
                const low = pos[head[a]], high = pos[a];
                left = merge(left, flip(read(low, high)));
                a = parent[head[a]];
            } else {
                const low = pos[head[b]], high = pos[b];
                right = merge(read(low, high), right);
                b = parent[head[b]];
            }
        }
        const low = Math.min(pos[a], pos[b]), high = Math.max(pos[a], pos[b]);
        let middle = read(low, high);
        if (pos[a] > pos[b]) middle = flip(middle);
        const total = merge(merge(left, middle), right);
        return total.ok;
    }

    const answers = [];
    for (let q = 0; q < queries.length; q += 3) {
        const kind = queries[q], x = queries[q + 1], y = queries[q + 2];
        if (kind === 2) {
            answers.push(pathOk(x, y));
            continue;
        }
        let node = pos[x] + leaves;
        tree[node] = single(y);
        while (node > 1) {
            node = node >> 1;
            tree[node] = merge(tree[2 * node], tree[2 * node + 1]);
        }
    }
    return answers;
}
