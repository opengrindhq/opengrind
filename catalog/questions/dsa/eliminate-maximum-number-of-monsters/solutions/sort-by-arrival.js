function eliminateMaximum(dist, speed) {
    // The first whole minute at or after which each monster has reached the city.
    const arrivals = dist.map((d, i) => Math.floor((d + speed[i] - 1) / speed[i]));
    arrivals.sort((a, b) => a - b);
    for (let shot = 0; shot < arrivals.length; shot++) {
        // The shot number `shot` lands at minute `shot`, and it must land before this monster arrives.
        if (arrivals[shot] <= shot) {
            return shot;
        }
    }
    return arrivals.length;
}
