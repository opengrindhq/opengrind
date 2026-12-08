function pointSegmentDistance(px, py, ax, ay, bx, by) {
    const dx = bx - ax, dy = by - ay;
    const lengthSq = dx * dx + dy * dy;
    const along = (px - ax) * dx + (py - ay) * dy;
    if (lengthSq === 0 || along <= 0) return Math.hypot(px - ax, py - ay);
    if (along >= lengthSq) return Math.hypot(px - bx, py - by);
    const cross = dx * (py - ay) - dy * (px - ax);
    return Math.abs(cross) / Math.sqrt(lengthSq);
}
