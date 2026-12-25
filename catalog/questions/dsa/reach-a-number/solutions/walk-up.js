function reachNumber(target) {
  const goal = Math.abs(target);
  let total = 0;
  let moves = 0;
  let gap = -goal;
  while (gap < 0 || gap % 2 !== 0) {
    moves++;
    total += moves;
    gap = total - goal;
  }
  return moves;
}
