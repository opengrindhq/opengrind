function maxDistance(position, m) {
    const spots = [...position].sort((a, b) => a - b);
    let best = 1;
    for (let gap = 1; gap <= spots[spots.length - 1] - spots[0]; gap++) {
        const balls = [spots[0]];
        for (let i = 1; i < spots.length; i++) {
            const apart = spots[i] - balls[balls.length - 1];
            if (apart >= gap) balls.push(spots[i]);
        }
        if (balls.length >= m) best = gap;  // wider than every gap that fit before it
    }
    return best;
}
