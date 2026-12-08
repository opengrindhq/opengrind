function minSideJumps(obstacles) {
    const inf = obstacles.length + 1;
    const jumps = [1, 0, 1];
    for (let i = 1; i < obstacles.length; i++) {
        const blocked = obstacles[i] - 1;
        if (blocked >= 0) jumps[blocked] = inf;
        const best = Math.min(...jumps);
        for (let lane = 0; lane < 3; lane++) {
            if (lane !== blocked) jumps[lane] = Math.min(jumps[lane], best + 1);
        }
    }
    return Math.min(...jumps);
}
