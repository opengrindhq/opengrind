function maxSegments(n, x, y, z) {
    const best = new Array(n + 1).fill(-1);
    best[0] = 0;
    const pieces = [x, y, z];
    for (let len = 1; len <= n; len++) {
        for (const piece of pieces) {
            if (piece <= len && best[len - piece] >= 0) {
                best[len] = Math.max(best[len], best[len - piece] + 1);
            }
        }
    }
    return best[n];
}
