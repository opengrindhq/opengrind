function nearestValidPoint(x, y, points) {
    let bestDist = Infinity;
    let bestIdx = -1;
    for (let i = 0; i < points.length; i++) {
        const px = points[i][0];
        const py = points[i][1];
        if (px === x || py === y) {
            const dist = Math.abs(px - x) + Math.abs(py - y);
            if (dist < bestDist) {
                bestDist = dist;
                bestIdx = i;
            }
        }
    }
    return bestIdx;
}
