function visibleMountains(peaks) {
    const counts = new Map();
    for (const [x, y] of peaks) {
        const key = (x - y) + "," + (x + y);
        counts.set(key, (counts.get(key) || 0) + 1);
    }
    const bases = [...counts.keys()].map(k => k.split(",").map(Number));
    bases.sort((a, b) => a[0] - b[0] || b[1] - a[1]);
    let visible = 0, furthest = 0;
    for (const [left, right] of bases) {
        if (right > furthest && counts.get(left + "," + right) === 1) visible++;
        furthest = Math.max(furthest, right);
    }
    return visible;
}
