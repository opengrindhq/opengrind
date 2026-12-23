function kClosest(points, k) {
    const keep = [];
    for (let i = 0; i < points.length; i++) {
        const [xi, yi] = points[i];
        const di = xi * xi + yi * yi;
        let nearer = 0;
        for (let j = 0; j < points.length; j++) {
            const [xj, yj] = points[j];
            const dj = xj * xj + yj * yj;
            // A tie counts as nearer only when the other point comes earlier in the list.
            if (dj < di || (dj === di && j < i)) {
                nearer++;
            }
        }
        if (nearer < k) {
            keep.push([xi, yi]);
        }
    }
    return keep;
}
