function shortestPath(colonies, houses, paths, sourceColony, sourceHouse, targetColony, targetHouse) {
    const total = colonies * houses;
    const adj = Array.from({length: total}, () => []);
    for (const [fc, fh, tc, th] of paths) {
        adj[fc * houses + fh].push(tc * houses + th);
    }
    for (let colony = 0; colony < colonies; colony++) {
        const first = colony * houses, last = first + houses - 1;
        for (let v = first; v <= last; v++) {
            for (let u = first; u <= last; u++) {
                if (u !== v) adj[v].push(u);
            }
        }
        if (colony + 1 < colonies) {
            adj[last].push(last + 1);
            adj[last + 1].push(last);
        }
    }
    const start = sourceColony * houses + sourceHouse;
    const goal = targetColony * houses + targetHouse;
    const dist = new Array(total).fill(-1); // fewest seconds to each house; -1 means no time yet
    dist[start] = 0;
    const queue = [start];
    let head = 0;
    while (head < queue.length) {
        const v = queue[head++];
        const c = Math.floor(v / houses), h = v % houses; // v is house h of colony c
        const d = dist[v];
        const moves = adj[v];
        if (v === goal) return d;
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
