function maxWidthOfVerticalArea(points) {
    const xs = points.map(p => p[0]).sort((a, b) => a - b);
    let maxWidth = 0;
    for (let i = 1; i < xs.length; i++) {
        const gap = xs[i] - xs[i - 1];
        if (gap > maxWidth) {
            maxWidth = gap;
        }
    }
    return maxWidth;
}
