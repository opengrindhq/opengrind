/**
 * @param {number} maxTime
 * @param {number[][]} edges
 * @param {number[]} passingFees
 * @return {number}
 */
function minCost(maxTime, edges, passingFees) {
    const unreached = -1;
    const n = passingFees.length;
    // best[t][c]: the least toll paid so far to stand in city c after exactly t minutes.
    const best = [];
    for (let t = 0; t <= maxTime; t++) best.push(new Array(n).fill(unreached));
    const adj = Array.from({ length: n }, () => []);
    for (const [x, y, t] of edges) {
        adj[x].push([y, t]);
        adj[y].push([x, t]);
    }
    best[0][0] = passingFees[0];
    for (let now = 0; now <= maxTime; now++) {
        for (let city = 0; city < n; city++) {
            const paid = best[now][city];
            if (paid === unreached) continue;
            for (const [nxt, t] of adj[city]) {
                const arrive = now + t;
                if (arrive > maxTime) continue;
                const toll = paid + passingFees[nxt];
                const slot = best[arrive];
                if (slot[nxt] === unreached || toll < slot[nxt]) slot[nxt] = toll;
            }
        }
    }
    let answer = -1;
    for (let t = 0; t <= maxTime; t++) {
        const here = best[t][n - 1];
        if (here !== unreached && (answer === -1 || here < answer)) answer = here;
    }
    return answer;
}
