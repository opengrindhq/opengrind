function shortestPath(colonies, houses, paths, sourceColony, sourceHouse, targetColony, targetHouse) {
    const total = colonies * houses;
    const adj = Array.from({length: total}, () => []);
    for (const [fc, fh, tc, th] of paths) {
        adj[fc * houses + fh].push(tc * houses + th);
    }
    const start = sourceColony * houses + sourceHouse;
    const goal = targetColony * houses + targetHouse;
    const dist = new Array(total).fill(-1); // fewest seconds to each house; -1 means no time yet
    const opened = new Array(colonies).fill(false);
    dist[start] = 0;
    const queue = [start];
    let head = 0;
    while (head < queue.length) {
        const v = queue[head++];
        const c = Math.floor(v / houses), h = v % houses;
        const d = dist[v];
        if (v === goal) return d;
        const moves = adj[v].slice(); // the houses to try from here
        if (h === houses - 1 && c + 1 < colonies) moves.push(v + 1);
        if (h === 0 && c > 0) moves.push(v - 1);
        if (!opened[c]) {
            // The first house taken here gives the whole colony its time, once.
            opened[c] = true;
            for (let u = c * houses; u < (c + 1) * houses; u++) moves.push(u);
        }
        const after = d + 1;
        for (const u of moves) {
            if (dist[u] === -1) {
                dist[u] = after;
                queue.push(u);
            }
        }
    }
    return -1;
}
