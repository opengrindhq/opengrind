function eliminateMaximum(dist, speed) {
    const arrivals = dist.map((d, i) => {
        const whole = Math.floor(d / speed[i]); // full minutes it walks
        const left = d % speed[i]; // what is still to go after them
        // The first whole minute at which this monster is in the city.
        return left > 0 ? whole + 1 : whole;
    });
    arrivals.sort((a, b) => a - b);
    for (let shot = 0; shot < arrivals.length; shot++) {
        const arrival = arrivals[shot];
        // Shot number `shot` is fired at minute `shot`, and must come before this monster arrives.
        if (arrival <= shot) {
            return shot;
        }
    }
    return arrivals.length;
}
