function shortestPath(colonies, houses, paths, sourceColony, sourceHouse, targetColony, targetHouse) {
    const total = colonies * houses;
    const adj = Array.from({length: total}, () => []);
    for (const [fc, fh, tc, th] of paths) {
        adj[fc * houses + fh].push(tc * houses + th);
    }
    const start = sourceColony * houses + sourceHouse;
    const goal = targetColony * houses + targetHouse;
    const dist = new Array(total).fill(-1);
    const opened = new Array(colonies).fill(false);
    dist[start] = 0;
    const queue = [start];
    let head = 0;
    while (head < queue.length) {
        const v = queue[head++];
        if (v === goal) return dist[v];
        const d = dist[v];
        const c = Math.floor(v / houses), h = v % houses;
        const nxt = adj[v].slice();
        if (h === houses - 1 && c + 1 < colonies) nxt.push(v + 1);
        if (h === 0 && c > 0) nxt.push(v - 1);
        if (!opened[c]) {
            opened[c] = true;
            for (let u = c * houses; u < (c + 1) * houses; u++) nxt.push(u);
        }
        for (const u of nxt) {
            if (dist[u] === -1) {
                dist[u] = d + 1;
                queue.push(u);
            }
        }
    }
    return -1;
}
