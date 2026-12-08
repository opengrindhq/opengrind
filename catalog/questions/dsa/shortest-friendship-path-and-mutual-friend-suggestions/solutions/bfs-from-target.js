function friendshipPath(graph, source, target) {
    const n = graph.length;
    const dist = new Array(n).fill(-1);
    dist[target] = 0;
    const queue = [target];
    for (let head = 0; head < queue.length; head++) {
        const u = queue[head];
        for (const v of graph[u]) {
            if (dist[v] === -1) {
                dist[v] = dist[u] + 1;
                queue.push(v);
            }
        }
    }
    const path = [];
    let distance = -1;
    if (dist[source] !== -1) {
        distance = dist[source];
        path.push(source);
        let cur = source;
        while (cur !== target) {
            let best = -1;
            for (const v of graph[cur]) {
                if (dist[v] === dist[cur] - 1 && (best === -1 || v < best)) best = v;
            }
            cur = best;
            path.push(cur);
        }
    }
    const blocked = new Array(n).fill(false);
    blocked[source] = true;
    for (const f of graph[source]) blocked[f] = true;
    const counts = new Array(n).fill(0);
    for (const f of graph[source]) {
        for (const u of graph[f]) {
            if (!blocked[u]) counts[u]++;
        }
    }
    const ranked = [];
    for (let u = 0; u < n; u++) {
        if (counts[u] > 0) ranked.push(u);
    }
    ranked.sort((a, b) => counts[b] - counts[a] || a - b);
    return [path, [distance], ranked];
}
