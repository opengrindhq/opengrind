function minRefuelStops(target, startFuel, stations) {
    // reach[j] is the furthest mile the car can get to with j stops, using only the stations looked at so far.
    const n = stations.length;
    const reach = new Array(n + 1).fill(0);
    reach[0] = startFuel;
    for (let i = 0; i < n; i++) {
        const [pos, amount] = stations[i];
        // Walk the counts downwards, so a station is never used twice in the same pass.
        for (let j = i; j >= 0; j--) {
            const more = j + 1; // the count if the car stops here too
            if (reach[j] >= pos) {
                const further = reach[j] + amount;
                reach[more] = Math.max(reach[more], further);
            }
        }
    }
    for (let stops = 0; stops <= n; stops++) {
        if (reach[stops] >= target) return stops;
    }
    return -1;
}
