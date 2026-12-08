function minimumTotalDistance(robot, factory) {
    const robots = [...robot].sort((a, b) => a - b);
    const sites = [...factory].sort((a, b) => a[0] - b[0]);
    const n = robots.length;
    // best[i]: the least total distance to repair the first i robots with the factories seen so far.
    let best = new Array(n + 1).fill(Infinity);
    best[0] = 0;
    for (const [pos, limit] of sites) {
        const nxt = best.slice();
        for (let i = 1; i <= n; i++) {
            let cost = 0;
            for (let k = 1; k <= Math.min(limit, i); k++) {
                cost += Math.abs(robots[i - k] - pos);
                nxt[i] = Math.min(nxt[i], best[i - k] + cost);
            }
        }
        best = nxt;
    }
    return best[n];
}
