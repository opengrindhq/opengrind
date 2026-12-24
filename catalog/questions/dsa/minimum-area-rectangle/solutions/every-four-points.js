function minAreaRect(points) {
    const n = points.length;
    let best = -1;
    for (let a = 0; a < n - 3; a++) {
        for (let b = a + 1; b < n - 2; b++) {
            for (let c = b + 1; c < n - 1; c++) {
                for (let d = c + 1; d < n; d++) {
                    const xs = [points[a][0], points[b][0], points[c][0], points[d][0]].sort((p, q) => p - q);
                    const ys = [points[a][1], points[b][1], points[c][1], points[d][1]].sort((p, q) => p - q);
                    const width = xs[2] - xs[0], height = ys[2] - ys[0];
                    // Two x values, each used by two corners, and two y values, each used by two corners.
                    const pairsUp = xs[0] === xs[1] && xs[2] === xs[3] && ys[0] === ys[1] && ys[2] === ys[3];
                    const area = width * height;
                    if (pairsUp && area > 0 && (best < 0 || area < best)) best = area;
                }
            }
        }
    }
    return best < 0 ? 0 : best;
}
