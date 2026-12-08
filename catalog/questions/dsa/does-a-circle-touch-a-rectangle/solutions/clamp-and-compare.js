function checkOverlap(radius, xCenter, yCenter, x1, y1, x2, y2) {
    // The rectangle point nearest the centre: each coordinate is held inside the rectangle's range.
    const nearestX = Math.min(Math.max(xCenter, x1), x2);
    const nearestY = Math.min(Math.max(yCenter, y1), y2);
    const dx = nearestX - xCenter;
    const dy = nearestY - yCenter;
    return dx * dx + dy * dy <= radius * radius;
}
