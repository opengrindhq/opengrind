function lowerBound(a, key) {
    let lo = 0, hi = a.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (a[mid] < key) lo = mid + 1; else hi = mid;
    }
    return lo;
}

function minTotalDistance(n, gates, fishermen) {
    const orders = [[0, 1, 2], [0, 2, 1], [1, 0, 2], [1, 2, 0], [2, 0, 1], [2, 1, 0]];
    let best = null;
    for (const order of orders) {
        const free = [];
        for (let i = 1; i <= n; i++) free.push(i);
        let total = 0;
        for (const idx of order) {
            const g = gates[idx], k = fishermen[idx];
            let hi = lowerBound(free, g);
            let lo = hi - 1;
            for (let s = 0; s < k; s++) {
                if (lo >= 0 && (hi >= free.length || g - free[lo] <= free[hi] - g)) {
                    total += g - free[lo];
                    lo--;
                } else {
                    total += free[hi] - g;
                    hi++;
                }
            }
            free.splice(lo + 1, hi - lo - 1);
        }
        if (best === null || total < best) best = total;
    }
    return best;
}
