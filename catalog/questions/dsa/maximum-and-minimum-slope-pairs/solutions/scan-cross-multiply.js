function slopeExtremes(points) {
    // Rise and run of pair i, with the run always positive. Products can pass 2^53, so they use BigInt.
    const pairOf = (i) => {
        let dx = points[i + 1][0] - points[i][0];
        let dy = points[i + 1][1] - points[i][1];
        if (dx < 0) {
            dx = -dx;
            dy = -dy;
        }
        return [dy, dx];
    };
    let hi = 0, lo = 0;
    let [hiDy, hiDx] = pairOf(0);
    let [loDy, loDx] = [hiDy, hiDx];
    for (let i = 1; i + 1 < points.length; i++) {
        const [dy, dx] = pairOf(i);
        if (BigInt(dy) * BigInt(hiDx) > BigInt(hiDy) * BigInt(dx)) {
            hi = i;
            [hiDy, hiDx] = [dy, dx];
        }
        if (BigInt(dy) * BigInt(loDx) < BigInt(loDy) * BigInt(dx)) {
            lo = i;
            [loDy, loDx] = [dy, dx];
        }
    }
    return [hi, lo];
}
