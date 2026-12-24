function isRectangleCover(rectangles) {
    let area = 0;
    let left = Infinity, bottom = Infinity, right = -Infinity, top = -Infinity;
    for (const [x1, y1, x2, y2] of rectangles) {
        area += (x2 - x1) * (y2 - y1);
        left = Math.min(left, x1);
        bottom = Math.min(bottom, y1);
        right = Math.max(right, x2);
        top = Math.max(top, y2);
    }
    const boxArea = (right - left) * (top - bottom);
    if (area !== boxArea) return false;
    const n = rectangles.length;
    for (let i = 0; i < n - 1; i++) {
        const [ax1, ay1, ax2, ay2] = rectangles[i];
        for (let j = i + 1; j < n; j++) {
            const [bx1, by1, bx2, by2] = rectangles[j];
            if (ax1 < bx2 && bx1 < ax2 && ay1 < by2 && by1 < ay2) return false;
        }
    }
    return true;
}
