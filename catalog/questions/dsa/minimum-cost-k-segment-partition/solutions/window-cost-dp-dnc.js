function minSplitCost(taskIds, k) {
    const n = taskIds.length;
    const prev = new Array(n).fill(-1);
    const lastSeen = new Map();
    for (let r = 0; r < n; r++) {
        if (lastSeen.has(taskIds[r])) prev[r] = lastSeen.get(taskIds[r]);
        lastSeen.set(taskIds[r], r);
    }
    const cost = [];
    for (let l = 0; l < n; l++) cost.push(new Array(n).fill(0));
    for (let l = 0; l < n; l++) {
        let running = 0;
        for (let r = l; r < n; r++) {
            if (prev[r] >= l) running += r - prev[r];
            cost[l][r] = running;
        }
    }
    const INF = Infinity;
    let layer = new Array(n + 1).fill(INF);
    for (let m = 1; m <= n; m++) layer[m] = cost[0][m - 1];
    for (let j = 2; j <= k; j++) {
        const nxt = new Array(n + 1).fill(INF);
        const fill = (lo, hi, optLo, optHi) => {
            if (lo > hi) return;
            const mid = Math.floor((lo + hi) / 2);
            let bestVal = INF, bestS = optLo;
            for (let s = optLo; s <= Math.min(optHi, mid - 1); s++) {
                const v = layer[s] + cost[s][mid - 1];
                if (v < bestVal) { bestVal = v; bestS = s; }
            }
            nxt[mid] = bestVal;
            fill(lo, mid - 1, optLo, bestS);
            fill(mid + 1, hi, bestS, optHi);
        };
        fill(j, n, j - 1, n - 1);
        layer = nxt;
    }
    return layer[n];
}
