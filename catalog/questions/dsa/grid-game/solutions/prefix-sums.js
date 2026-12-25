function gridGame(grid) {
  const [top, bottom] = grid;
  const n = top.length;
  // The first robot drops from the top row to the bottom row at column j. The second robot then
  // gets the larger of: the top points right of j, or the bottom points left of j.
  let topRight = top.reduce((sum, v) => sum + v, 0);
  let bottomLeft = 0;
  let best = Infinity;
  for (let j = 0; j < n; j++) {
    topRight -= top[j];
    const second = Math.max(topRight, bottomLeft);
    best = Math.min(best, second);
    bottomLeft += bottom[j];
  }
  return best;
}
