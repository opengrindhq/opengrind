function maxPoints(points) {
    let done = [0, 0, 0];
    for (const row of points) {
        const next = [0, 0, 0];
        for (let j = 0; j < 3; j++) {
            let best = 0;
            for (let k = 0; k < 3; k++) if (k !== j) best = Math.max(best, done[k]);
            next[j] = row[j] + best;
        }
        done = next;
    }
    return Math.max(...done);
}
