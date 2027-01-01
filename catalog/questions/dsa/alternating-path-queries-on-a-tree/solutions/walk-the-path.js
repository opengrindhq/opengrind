function alternatingPathQueries(heights, edges, queries) {
    const n = heights.length;
    heights = heights.slice();
    const adj = Array.from({length: n}, () => []);
    for (let i = 0; i < edges.length; i += 2) {
        adj[edges[i]].push(edges[i + 1]);
        adj[edges[i + 1]].push(edges[i]);
    }

    // Root the tree at city 0, so every other city has one parent to climb to.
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

    const answers = [];
    for (let q = 0; q < queries.length; q += 3) {
        const kind = queries[q];
        let x = queries[q + 1], y = queries[q + 2];
        if (kind === 1) {
            heights[x] = y;
            continue;
        }
        // Climb from both ends, always from the deeper one, until they meet.
        const front = [x], back = [];
        while (x !== y) {
            if (depth[x] >= depth[y]) {
                x = parent[x];
                front.push(x);
            } else {
                back.push(y);
                y = parent[y];
            }
        }
        // back was collected from the far end, so turn it round.
        const path = front.concat(back.reverse());
        let ok = true;
        let last = 0;
        for (let i = 1; i < path.length; i++) {
            const prev = path[i - 1], here = path[i];
            const step = Math.sign(heights[here] - heights[prev]);
            if (step === 0 || step === last) {
                ok = false;
                break;
            }
            last = step;
        }
        answers.push(ok);
    }
    return answers;
}
