function minMaxLatency(capacities, loads) {
    const n = capacities.length;
    const excess = [], spare = [];
    for (let i = 0; i < n; i++) {
        excess.push(Math.max(0, loads[i] - capacities[i]));
        spare.push(Math.max(0, capacities[i] - loads[i]));
    }
    const feasible = (limit) => {
        const needs = [], room = [];
        let nh = 0, rh = 0;
        for (let p = 0; p < n; p++) {
            if (nh < needs.length && needs[nh][0] + limit < p) return false;
            while (rh < room.length && room[rh][0] + limit < p) rh++;
            if (excess[p] > 0) {
                let left = excess[p];
                while (left > 0 && rh < room.length) {
                    const take = Math.min(left, room[rh][1]);
                    room[rh][1] -= take;
                    left -= take;
                    if (room[rh][1] === 0) rh++;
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
                if (left > 0) room.push([p, left]);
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
