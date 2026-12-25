function eliminateMaximum(dist, speed) {
    const arrivals = [];
    const alive = [];
    for (let i = 0; i < dist.length; i++) {
        const whole = Math.floor(dist[i] / speed[i]); // full minutes it walks
        const left = dist[i] % speed[i]; // what is still to go after them
        // The first whole minute at which this monster is in the city.
        arrivals.push(left > 0 ? whole + 1 : whole);
        alive.push(i);
    }
    let shots = 0;
    while (alive.length > 0) {
        let at = 0;
        for (let k = 1; k < alive.length; k++) {
            if (arrivals[alive[k]] < arrivals[alive[at]]) at = k;
        }
        const soonest = alive[at];
        if (arrivals[soonest] <= shots) break;
        alive.splice(at, 1);
        shots++;
    }
    return shots;
}
