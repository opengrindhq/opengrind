function outerTrees(trees) {
    const pts = trees.slice().sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const lower = chain(pts);
    const upper = chain(pts.slice().reverse());
    // The two chains share their end trees, so key each tree by its position.
    const fence = new Map();
    for (const p of [...lower, ...upper]) fence.set(`${p[0]},${p[1]}`, p);
    return [...fence.values()];
}

function chain(points) {
    const hull = [];
    for (const p of points) {
        while (hull.length >= 2) {
            const prev = hull[hull.length - 2], last = hull[hull.length - 1];
            const turn = cross(prev, last, p);
            // Only a right (clockwise) turn removes a tree, so trees on a straight side stay.
            if (turn >= 0) break;
            hull.pop();
        }
        hull.push(p);
    }
    return hull;
}

function cross(o, a, b) {
    return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]);
}
