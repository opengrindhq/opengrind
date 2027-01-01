function countTrapezoids(points) {
    // True when segment p-q is parallel to segment r-s and on a different line.
    const sidesMatch = ([p, q, r, s]) => {
        const px = points[p][0], py = points[p][1];
        const qx = points[q][0], qy = points[q][1];
        const rx = points[r][0], ry = points[r][1];
        const sx = points[s][0], sy = points[s][1];
        const sameWay = (qx - px) * (sy - ry) === (qy - py) * (sx - rx);
        return sameWay && (qx - px) * (ry - py) !== (qy - py) * (rx - px);
    };
    const n = points.length;
    let total = 0;
    for (let i = 0; i < n - 3; i++) {
        for (let j = i + 1; j < n - 2; j++) {
            for (let k = j + 1; k < n - 1; k++) {
                for (let m = k + 1; m < n; m++) {
                    // Four points split into two pairs in three ways.
                    const splits = [[i, j, k, m], [i, k, j, m], [i, m, j, k]];
                    const parallel = splits.filter(sidesMatch);
                    // One parallel split or two, it is still one shape.
                    if (parallel.length > 0) total++;
                }
            }
        }
    }
    return total;
}
