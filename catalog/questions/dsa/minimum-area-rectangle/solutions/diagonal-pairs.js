function minAreaRect(points) {
    // Each point becomes one number, so the set can be searched quickly.
    const present = new Set(points.map(([x, y]) => x * 100001 + y));
    let best = -1;
    for (let i = 0; i < points.length; i++) {
        const [x1, y1] = points[i];
        for (let j = i + 1; j < points.length; j++) {
            const [x2, y2] = points[j];
            // Opposite corners must differ in both x and y.
            if (x1 === x2 || y1 === y2) continue;
            if (present.has(x1 * 100001 + y2) && present.has(x2 * 100001 + y1)) {
                const area = Math.abs(x1 - x2) * Math.abs(y1 - y2);
                if (best < 0 || area < best) best = area;
            }
        }
    }
    return best < 0 ? 0 : best;
}
