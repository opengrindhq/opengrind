function minimumTotalDistance(robot, factory) {
    const robots = [...robot].sort((a, b) => a - b);
    const sites = [...factory].sort((a, b) => a[0] - b[0]);
    const n = robots.length;
    const inf = Infinity;
    // best[i]: the least total distance to repair the first i robots with the factories seen so far.
    let best = new Array(n + 1).fill(inf);
    best[0] = 0;
    for (const [pos, limit] of sites) {
        const nxt = best.slice(); // this factory may take nobody
        for (let i = 1; i <= n; i++) {
            let walks = 0;
            for (let k = 1; k <= Math.min(limit, i); k++) {
                const first = i - k;
                const walk = Math.abs(robots[first] - pos);
                walks += walk; // the last k of the first i robots, all walking here
                const before = best[first];
                const total = before + walks;
                if (total < nxt[i]) nxt[i] = total;
            }
        }
        best = nxt;
    }
    return best[n];
}
