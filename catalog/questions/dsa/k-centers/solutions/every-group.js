function kCenters(dist, k) {
    const n = dist.length;
    let best = Infinity;
    for (let mask = 1; mask < (1 << n); mask++) {  // each bit of mask says whether one city has a server
        const servers = [];
        for (let s = 0; s < n; s++) {
            if ((mask >> s) & 1) servers.push(s);
        }
        if (servers.length !== k) continue;
        const nearest = dist.map((row) => Math.min(...servers.map((s) => row[s])));
        const worst = Math.max(...nearest);
        best = Math.min(best, worst);
    }
    return best;
}
