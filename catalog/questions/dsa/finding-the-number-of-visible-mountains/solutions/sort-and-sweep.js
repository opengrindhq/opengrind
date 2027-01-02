function visibleMountains(peaks) {
    const counts = new Map();
    for (const [x, y] of peaks) {
        const base = (x - y) + "," + (x + y);
        counts.set(base, (counts.get(base) || 0) + 1);
    }
    const bases = [...counts.keys()].map(k => k.split(",").map(Number));
    // Equal left ends put the longer base first, so a shorter one behind it is seen as hidden.
    bases.sort((a, b) => a[0] - b[0] || b[1] - a[1]);
    let visible = 0, furthest = 0;
    for (const [left, right] of bases) {
        const copies = counts.get(left + "," + right);
        if (right > furthest && copies === 1) visible++;
        furthest = Math.max(furthest, right);
    }
    return visible;
}
