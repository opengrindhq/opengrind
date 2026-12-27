function minMaxLatency(capacities, loads) {
    const n = capacities.length;
    const excess = [], spare = [];
    for (let i = 0; i < n; i++) {
        excess.push(Math.max(0, loads[i] - capacities[i]));
        spare.push(Math.max(0, capacities[i] - loads[i]));
    }
    for (let limit = 0; limit < n; limit++) {
        const needs = [], room = [];
        let nh = 0, rh = 0, stuck = false;
        for (let p = 0; p < n; p++) {
            stuck = nh < needs.length && needs[nh][0] + limit < p;
            if (stuck) break;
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
        if (!stuck && nh >= needs.length) return limit;
    }
    return -1;
}
