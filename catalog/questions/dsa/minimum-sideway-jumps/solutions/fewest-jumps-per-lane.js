function minSideJumps(obstacles) {
    const inf = obstacles.length + 1; // more than any real answer, so it never wins
    // jumps[lane]: fewest side jumps to stand in lane + 1 at the current point.
    const jumps = [1, 0, 1];
    for (let point = 1; point < obstacles.length; point++) {
        const blocked = obstacles[point] - 1; // -1 when the point is clear
        if (blocked >= 0) jumps[blocked] = inf;
        const best = Math.min(...jumps);
        for (let lane = 0; lane < 3; lane++) {
            if (lane !== blocked && best + 1 < jumps[lane]) jumps[lane] = best + 1;
        }
    }
    const fewest = Math.min(...jumps);
    return fewest;
}
