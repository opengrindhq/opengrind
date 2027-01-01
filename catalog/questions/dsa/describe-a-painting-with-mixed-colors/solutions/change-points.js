function splitPainting(segments) {
    // change[x]: how the sum of the colors covering the number line changes when it reaches position x.
    const change = new Map();
    for (const [start, end, color] of segments) {
        change.set(start, (change.get(start) || 0) + color);
        change.set(end, (change.get(end) || 0) - color);
    }
    const points = [...change].sort((a, b) => a[0] - b[0]);
    const painting = [];
    let total = 0;
    // The set of colors cannot change between two neighbouring points, so each stretch between them is one piece or bare.
    for (let i = 0; i + 1 < points.length; i++) {
        const [left, delta] = points[i];
        const right = points[i + 1][0];
        total += delta;
        if (total > 0) painting.push([left, right, total]);
    }
    return painting;
}
