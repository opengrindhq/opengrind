function fallingSquares(positions) {
  const landed = []; // [left, right, top] for every square that has stopped
  let best = 0;
  const answer = [];
  for (const [left, side] of positions) {
    const right = left + side;
    let base = 0; // the ground, until a landed square is found beneath
    for (const [otherLeft, otherRight, otherTop] of landed) {
      if (otherLeft < right && left < otherRight) base = Math.max(base, otherTop);
    }
    const top = base + side;
    landed.push([left, right, top]);
    best = Math.max(best, top);
    answer.push(best);
  }
  return answer;
}
