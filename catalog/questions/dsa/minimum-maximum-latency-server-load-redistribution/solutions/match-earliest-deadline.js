function minMaxLatency(capacities, loads) {
    const n = capacities.length;
    const excess = [], spare = [];
    for (let i = 0; i < n; i++) {
        excess.push(Math.max(0, loads[i] - capacities[i]));
        spare.push(Math.max(0, capacities[i] - loads[i]));
    }
    const feasible = (limit) => {
        const needs = [], freeRoom = [];
        let nh = 0, fh = 0;
        for (let p = 0; p < n; p++) {
            if (nh < needs.length && needs[nh][0] + limit < p) return false;
            while (fh < freeRoom.length && freeRoom[fh][0] + limit < p) fh++;
            if (excess[p] > 0) {
                let left = excess[p];
                while (left > 0 && fh < freeRoom.length) {
                    const take = Math.min(left, freeRoom[fh][1]);
                    freeRoom[fh][1] -= take;
                    left -= take;
                    if (freeRoom[fh][1] === 0) fh++;
                }
                if (left > 0) needs.push([p, left]);
            }
            if (spare[p] > 0) {
                let left = spare[p];
                while (left > 0 && nh < needs.length) {
                    const take = Math.min(left, needs[nh][1]);
                    needs[nh][1] -= take;
                    left -= take;
                    if (needs[nh][1] === 0) nh++;
                }
                if (left > 0) freeRoom.push([p, left]);
            }
        }
        return nh >= needs.length;
    };
    if (!feasible(n - 1)) return -1;
    let lo = 0, hi = n - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (feasible(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
