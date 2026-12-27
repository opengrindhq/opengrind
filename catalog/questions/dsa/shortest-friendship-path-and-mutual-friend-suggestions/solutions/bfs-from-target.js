function friendshipPath(graph, source, target) {
    const n = graph.length;
    // dist[u] is how many hops user u is from the target. -1 means not reached.
    const dist = new Array(n).fill(-1);
    dist[target] = 0;
    const queue = [target];
    for (let head = 0; head < queue.length; head++) {
        const u = queue[head];
        const hops = dist[u] + 1;
        for (const v of graph[u]) {
            if (dist[v] === -1) {
                dist[v] = hops;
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
            // Every friend one hop closer can still finish on time, so the smallest one wins.
            const need = dist[cur] - 1;
            const friends = graph[cur];
            let best = -1;
            for (const v of friends) {
                if (dist[v] === need && (best === -1 || v < best)) best = v;
            }
            path.push(best);
            cur = best;
        }
    }
    // The source and its friends are never suggested.
    const blocked = new Array(n).fill(false);
    blocked[source] = true;
    for (const f of graph[source]) blocked[f] = true;
    const counts = new Array(n).fill(0);
    for (const f of graph[source]) {
        for (const other of graph[f]) {
            if (!blocked[other]) counts[other]++;
        }
    }
    const ranked = [];
    for (let u = 0; u < n; u++) {
        if (counts[u] > 0) ranked.push(u);
    }
    ranked.sort((a, b) => counts[b] - counts[a] || a - b);
    return [path, [distance], ranked];
}
