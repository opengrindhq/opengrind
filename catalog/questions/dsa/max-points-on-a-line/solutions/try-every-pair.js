function maxPoints(points) {
    const n = points.length;
    let best = Math.min(n, 2);
    for (let i = 0; i < n; i++) {
        const [x1, y1] = points[i];
        for (let j = i + 1; j < n; j++) {
            const [x2, y2] = points[j];
            const dx = x2 - x1, dy = y2 - y1;
            let count = 0;
            for (const [x, y] of points) {
                if (dx * (y - y1) === dy * (x - x1)) count++;
            }
            best = Math.max(best, count);
        }
    }
    return best;
}
