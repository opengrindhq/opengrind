function minCost(cost, roads, src, dst) {
    const n = cost.length;
    const adj = Array.from({length: n}, () => []);
    for (let k = 0; k < roads.length; k += 3) {
        adj[roads[k]].push([roads[k + 1], roads[k + 2]]);
        adj[roads[k + 1]].push([roads[k], roads[k + 2]]);
    }
    // phase 0: pass unused; 1: just used, on the step into this city, so leaving it costs double; 2: pass spent
    const best = Array.from({length: n}, () => [Infinity, Infinity, Infinity]);
    best[src][0] = 0;
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (heap[p][0] <= heap[i][0]) break;
            [heap[p], heap[i]] = [heap[i], heap[p]];
            i = p;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let m = i;
                if (l < heap.length && heap[l][0] < heap[m][0]) m = l;
                if (r < heap.length && heap[r][0] < heap[m][0]) m = r;
                if (m === i) break;
                [heap[m], heap[i]] = [heap[i], heap[m]];
                i = m;
            }
        }
        return top;
    };
    push([0, src, 0]);
    while (heap.length > 0) {
        const [d, u, phase] = pop();
        if (d > best[u][phase]) continue;
        if (u === dst) return d;
        // each move: the phase in the next city, and what leaving this one costs
        let moves;
        if (phase === 0) {
            moves = [[0, cost[u]], [1, 0]];
        } else if (phase === 1) {
            moves = [[2, 2 * cost[u]]];
        } else {
            moves = [[2, cost[u]]];
        }
        for (const [v, toll] of adj[u]) {
            for (const [nxt, leave] of moves) {
                const nd = d + leave + toll;
                if (nd < best[v][nxt]) {
                    best[v][nxt] = nd;
                    push([nd, v, nxt]);
                }
            }
        }
    }
    return -1;
}
