function outerTrees(trees) {
    const pts = trees.map((p) => [p[0], p[1]]).sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const fence = new Map();
    for (const p of chain(pts)) fence.set(`${p[0]},${p[1]}`, p);
    for (const p of chain(pts.slice().reverse())) fence.set(`${p[0]},${p[1]}`, p);
    return [...fence.values()];
}

function chain(points) {
    const hull = [];
    for (const p of points) {
        // Only clockwise turns are popped, so trees on a straight side stay on the fence.
        while (hull.length >= 2 && cross(hull[hull.length - 2], hull[hull.length - 1], p) < 0) {
            hull.pop();
        }
        hull.push(p);
    }
    return hull;
}

function cross(o, a, b) {
    return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]);
}
