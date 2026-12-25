function maxWidthOfVerticalArea(points) {
    const xs = points.map(p => p[0]).sort((a, b) => a - b); // y never matters
    let best = 0;
    for (let i = 1; i < xs.length; i++) {
        const left = xs[i - 1];
        const right = xs[i];
        const gap = right - left; // neighbours in order, so nothing is between them
        best = Math.max(best, gap);
    }
    return best;
}
