function checkOverlap(radius, xCenter, yCenter, x1, y1, x2, y2) {
    const limit = radius * radius;
    let smallest = Infinity;
    // The corners and the centre are whole numbers, so the rectangle's nearest point is one too.
    for (let x = x1; x <= x2; x++) {
        for (let y = y1; y <= y2; y++) {
            const dx = x - xCenter;
            const dy = y - yCenter;
            const squared = dx * dx + dy * dy;
            smallest = Math.min(smallest, squared);
        }
    }
    return smallest <= limit;
}
