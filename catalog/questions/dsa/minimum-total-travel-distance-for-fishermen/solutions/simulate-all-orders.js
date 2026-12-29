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
        for (let spot = 1; spot <= n; spot++) free.push(spot);
        const taken = [[], [], []];
        for (const i of order) {
            const g = gates[i];
            let hi = lowerBound(free, g);
            let lo = hi - 1;
            for (let person = 0; person < fishermen[i]; person++) {
                // The nearer of the two wins. A tie, or nothing left above, goes to the lower spot.
                if (lo >= 0 && (hi >= free.length || g - free[lo] <= free[hi] - g)) lo--;
                else hi++;
            }
            // The group filled one unbroken stretch of the free list: cut it out.
            taken[i] = free.splice(lo + 1, hi - lo - 1);
        }
        let total = 0;
        for (let i = 0; i < 3; i++) {
            for (const spot of taken[i]) total += Math.abs(spot - gates[i]);
        }
        if (best === null || total < best) best = total;
    }
    return best;
}
