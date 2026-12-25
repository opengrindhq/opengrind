function closestPair(points) {
    let best = -1;
    const n = points.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const dx = points[i][0] - points[j][0];
            const dy = points[i][1] - points[j][1];
            const d = dx * dx + dy * dy;
            if (best < 0 || d < best) best = d;
        }
    }
    return best;
}
