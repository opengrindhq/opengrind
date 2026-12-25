function computeArea(ax1, ay1, ax2, ay2, bx1, by1, bx2, by2) {
  let count = 0;
  for (let x = Math.min(ax1, bx1); x < Math.max(ax2, bx2); x++) {
    let inColumn = 0;
    for (let y = Math.min(ay1, by1); y < Math.max(ay2, by2); y++) {
      // (x, y) is the square's bottom-left corner. The right and top edges are left out.
      const inA = ax1 <= x && x < ax2 && ay1 <= y && y < ay2;
      const inB = bx1 <= x && x < bx2 && by1 <= y && y < by2;
      if (inA || inB) {
        inColumn++;
      }
    }
    count += inColumn;
  }
  return count;
}
