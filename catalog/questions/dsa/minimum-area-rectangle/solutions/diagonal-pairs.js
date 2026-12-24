function minAreaRect(points) {
    // Each point becomes one number, because a Set compares arrays by identity, not by content.
    const key = (x, y) => x * 100001 + y;
    const present = new Set(points.map(([x, y]) => key(x, y)));
    let best = -1;
    for (let i = 0; i < points.length - 1; i++) {
        const [x1, y1] = points[i];
        for (let j = i + 1; j < points.length; j++) {
            const [x2, y2] = points[j];
            const width = Math.abs(x1 - x2), height = Math.abs(y1 - y2);
            const area = width * height;
            // Points that share an x or a y span no area, so they can't be opposite corners.
            const rectangle = area > 0 && present.has(key(x1, y2)) && present.has(key(x2, y1));
            if (rectangle && (best < 0 || area < best)) best = area;
        }
    }
    return best < 0 ? 0 : best;
}
