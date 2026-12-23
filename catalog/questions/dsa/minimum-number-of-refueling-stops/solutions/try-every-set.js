function minRefuelStops(target, startFuel, stations) {
    // Try every set of stations, smallest sets first, and return the size of the first set that works.
    const furthest = (chosen) => {
        let fuel = startFuel;
        let at = 0;
        let reach = at + fuel; // the furthest mile the car can get to on the fuel it has
        for (const [pos, amount] of chosen) {
            if (reach < pos) break; // it runs dry before this station
            fuel -= pos - at;
            at = pos;
            fuel += amount;
            reach = at + fuel;
        }
        return reach;
    };

    // Does any set work that adds `left` more stations to chosen, all from position `from` on?
    const chosen = [];
    const anyWorks = (left, from) => {
        if (left === 0) {
            const reach = furthest(chosen);
            return reach >= target;
        }
        for (let i = from; i + left <= stations.length; i++) {
            chosen.push(stations[i]);
            const found = anyWorks(left - 1, i + 1);
            chosen.pop();
            if (found) return true;
        }
        return false;
    };

    for (let size = 0; size <= stations.length; size++) {
        if (anyWorks(size, 0)) return size;
    }
    return -1;
}
