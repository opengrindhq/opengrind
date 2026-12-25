// fromLeft[c]: the most that can arrive in column c from itself or any column to its left.
function sweepFromLeft(best) {
  const fromLeft = best.slice();
  for (let c = 1; c < best.length; c++) {
    const arriving = fromLeft[c - 1] - 1; // one more column sideways, one point less
    fromLeft[c] = Math.max(best[c], arriving);
  }
  return fromLeft;
}

// fromRight[c]: the same, from itself or any column to its right.
function sweepFromRight(best) {
  const fromRight = best.slice();
  for (let c = best.length - 2; c >= 0; c--) {
    const arriving = fromRight[c + 1] - 1;
    fromRight[c] = Math.max(best[c], arriving);
  }
  return fromRight;
}

function maxPoints(points) {
  const n = points[0].length;
  let best = points[0].slice(); // best[c]: the highest score of a path that ends at column c
  for (let r = 1; r < points.length; r++) {
    const left = sweepFromLeft(best);
    const right = sweepFromRight(best);
    const nextBest = new Array(n);
    for (let c = 0; c < n; c++) {
      const carried = Math.max(left[c], right[c]);
      nextBest[c] = points[r][c] + carried;
    }
    best = nextBest;
  }
  return Math.max(...best);
}
