function maxWidthOfVerticalArea(points) {
    let best = 0;
    const n = points.length;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const x1 = points[i][0];
            const x2 = points[j][0];
            const gap = x2 - x1;
            if (gap <= best) continue; // not a strip to the right, or too narrow to win
            const inside = pointInside(points, x1, x2);
            const empty = inside === -1;
            if (empty) best = gap;
        }
    }
    return best;
}

// The position of a point strictly between x1 and x2, or -1.
function pointInside(points, x1, x2) {
    for (let k = 0; k < points.length; k++) {
        if (x1 < points[k][0] && points[k][0] < x2) return k;
    }
    return -1;
}
