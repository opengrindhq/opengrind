function minLength(s, numOps) {
    const n = s.length;
    // mismatch[p][x] counts the characters among the first x that differ from p.
    const mismatch = [new Array(n + 1).fill(0), new Array(n + 1).fill(0)];
    for (let x = 0; x < n; x++) {
        mismatch[0][x + 1] = mismatch[0][x] + (s[x] === "1" ? 1 : 0);
        mismatch[1][x + 1] = mismatch[1][x] + (s[x] === "0" ? 1 : 0);
    }
    const fewestFlips = (limit) => {
        // score[p][j] is the best cost for the first j characters, ending in a piece of 1 - p, minus mismatch[p][j].
        const score = [new Array(n + 1).fill(0), new Array(n + 1).fill(0)];
        const cost = [0, 0];
        for (let x = 1; x <= n; x++) {
            const lo = Math.max(0, x - limit);
            const best = [Infinity, Infinity];
            for (let p = 0; p < 2; p++) {
                for (let j = lo; j < x; j++) {
                    best[p] = Math.min(best[p], score[p][j]);
                }
                cost[p] = best[p] + mismatch[p][x];
            }
            score[0][x] = cost[1] - mismatch[0][x];
            score[1][x] = cost[0] - mismatch[1][x];
        }
        return Math.min(cost[0], cost[1]);
    };
    let lo = 1, hi = n;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (fewestFlips(mid) <= numOps) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
