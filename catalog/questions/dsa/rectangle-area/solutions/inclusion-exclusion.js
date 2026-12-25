function area(x1, y1, x2, y2) {
  return (x2 - x1) * (y2 - y1);
}

function computeArea(ax1, ay1, ax2, ay2, bx1, by1, bx2, by2) {
  const areaA = area(ax1, ay1, ax2, ay2);
  const areaB = area(bx1, by1, bx2, by2);
  const total = areaA + areaB;

  // The shared part starts where the later rectangle starts and ends where the earlier one ends.
  const left = Math.max(ax1, bx1), right = Math.min(ax2, bx2);
  const bottom = Math.max(ay1, by1), top = Math.min(ay2, by2);
  // A negative side is a gap between the rectangles, so nothing is shared.
  const sharedWidth = Math.max(0, right - left);
  const sharedHeight = Math.max(0, top - bottom);
  const sharedArea = sharedWidth * sharedHeight;

  const covered = total - sharedArea;
  return covered;
}
