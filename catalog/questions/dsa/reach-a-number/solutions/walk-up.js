function reachNumber(target) {
  const goal = Math.abs(target);
  let total = 0;
  let moves = 0;
  while (total < goal || (total - goal) % 2 !== 0) {
    moves++;
    total += moves;
  }
  return moves;
}
