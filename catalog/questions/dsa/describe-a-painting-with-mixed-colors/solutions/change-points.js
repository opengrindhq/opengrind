function splitPainting(segments) {
    // change[x]: how the sum of the colors covering the number line changes when it reaches position x.
    const change = new Map();
    for (const [start, end, color] of segments) {
        change.set(start, (change.get(start) || 0) + color);
        change.set(end, (change.get(end) || 0) - color);
    }
    const points = [...change.keys()].sort((a, b) => a - b);
    const painting = [];
    let total = 0;
    // The set of colors cannot change between two neighbouring change points, so each gap between them is one piece.
    for (let i = 0; i + 1 < points.length; i++) {
        total += change.get(points[i]);
        if (total > 0) painting.push([points[i], points[i + 1], total]);
    }
    return painting;
}
