function survivedRobotsHealths(positions, healths, directions) {
    const health = healths.slice();
    // Robots still on the line, in order of position. Neighbours can only meet when the left one moves right
    // and the right one moves left. The closest such pair always collides next.
    const alive = Array.from({ length: positions.length }, (_, i) => i);
    alive.sort((a, b) => positions[a] - positions[b]);
    while (true) {
        let best = null;
        for (let k = 0; k + 1 < alive.length; k++) {
            const a = alive[k];
            const b = alive[k + 1];
            if (directions[a] === 'R' && directions[b] === 'L') {
                const gap = positions[b] - positions[a];
                if (best === null || gap < best[0]) best = [gap, k];
            }
        }
        if (best === null) break;
        const k = best[1];
        const a = alive[k];
        const b = alive[k + 1];
        const left = health[a];
        const right = health[b];
        if (left < right) {
            health[a] = 0;
            health[b] = right - 1;
            alive.splice(k, 1);
        } else if (left > right) {
            health[b] = 0;
            health[a] = left - 1;
            alive.splice(k + 1, 1);
        } else {
            health[a] = 0;
            health[b] = 0;
            alive.splice(k, 2);
        }
    }
    return health.filter((h) => h > 0);
}
