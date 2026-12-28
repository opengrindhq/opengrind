const LIMIT = 2000000000;
const INF = 1e18;

function modifiedGraphEdges(n, edges, source, destination, target) {
    const adj = Array.from({ length: n }, () => []);  // entries are [neighbour, edge index]
    const unknown = [];
    edges.forEach((e, i) => {
        adj[e[0]].push([e[1], i]);
        adj[e[1]].push([e[0], i]);
        if (e[2] === -1) unknown.push(i);
    });
    const m = unknown.length;

    // The first k unknown edges get weight 1; the rest get the largest allowed weight.
    const weightsWith = (k) => {
        const w = edges.map((e) => e[2]);
        unknown.forEach((i, j) => {
            w[i] = j < k ? 1 : LIMIT;
        });
        return w;
    };

    // Dijkstra from start, ignoring the edge numbered skip. The graph is small, so O(n^2) is fine.
    const distFrom = (w, start, skip) => {
        const dist = new Array(n).fill(INF);
        const done = new Array(n).fill(false);
        dist[start] = 0;
        for (let round = 0; round < n; round++) {
            let u = -1;
            for (let v = 0; v < n; v++) {
                if (!done[v] && (u === -1 || dist[v] < dist[u])) u = v;
            }
            if (u === -1 || dist[u] >= INF) break;
            done[u] = true;
            for (const [v, i] of adj[u]) {
                if (i !== skip && dist[u] + w[i] < dist[v]) dist[v] = dist[u] + w[i];
            }
        }
        return dist;
    };

    const distEnd = (k) => distFrom(weightsWith(k), source, -1)[destination];
    const toOutput = (w) => edges.map((e, i) => [e[0], e[1], w[i]]);

    const top = distEnd(0);
    if (top < target) return [];
    if (top === target) return toOutput(weightsWith(0));
    const bottom = distEnd(m);
    if (bottom > target) return [];

    // distEnd never rises as k grows, so find the first k that reaches the target.
    let lo = 1, hi = m;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        const shortest = distEnd(mid);
        if (shortest <= target) hi = mid;
        else lo = mid + 1;
    }

    const w = weightsWith(lo - 1);
    const e = unknown[lo - 1];
    const u = edges[e][0], v = edges[e][1];
    const ds = distFrom(w, source, e);
    const dt = distFrom(w, destination, e);
    // The shortest route through e is w[e] plus two distances that avoid e. Pick w[e] so it totals the target.
    const oneWay = ds[u] + dt[v];
    const otherWay = ds[v] + dt[u];
    const rest = Math.min(oneWay, otherWay);
    const fixed = target - rest;
    w[e] = fixed;
    return toOutput(w);
}
