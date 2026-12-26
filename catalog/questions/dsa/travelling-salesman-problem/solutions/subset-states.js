function minTour(dist) {
    const n = dist.length;
    const full = (1 << n) - 1;
    const INF = 2 ** 60;
    const best = [];
    for (let mask = 0; mask <= full; mask++) best.push(new Array(n).fill(INF));
    best[1][0] = 0;
    for (let mask = 1; mask <= full; mask += 2) {
        for (let last = 0; last < n; last++) {
            const cost = best[mask][last];
            if (cost === INF || ((mask >> last) & 1) === 0) continue;
            for (let nxt = 0; nxt < n; nxt++) {
                if ((mask >> nxt) & 1) continue;
                const nmask = mask | (1 << nxt);
                const cand = cost + dist[last][nxt];
                if (cand < best[nmask][nxt]) best[nmask][nxt] = cand;
            }
        }
    }
    let answer = INF;
    for (let last = 1; last < n; last++) {
        const home = dist[last][0];
        const tour = best[full][last] + home;
        if (tour < answer) answer = tour;
    }
    return answer;
}
