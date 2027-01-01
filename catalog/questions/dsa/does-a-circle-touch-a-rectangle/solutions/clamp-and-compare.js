// The number from low to high that is closest to value.
function clamp(value, low, high) {
    return Math.min(Math.max(value, low), high);
}

function checkOverlap(radius, xCenter, yCenter, x1, y1, x2, y2) {
    const limit = radius * radius;
    // The rectangle's nearest point to the centre, one direction at a time.
    const nearestX = clamp(xCenter, x1, x2);
    const nearestY = clamp(yCenter, y1, y2);
    const dx = nearestX - xCenter;
    const dy = nearestY - yCenter;
    const squared = dx * dx + dy * dy;
    return squared <= limit;
}
