function fallingSquares(positions) {
  const lefts = [];
  const sides = [];
  const tops = [];
  const answer = [];
  let best = 0;
  for (const [left, side] of positions) {
    const right = left + side;
    let base = 0;
    for (let j = 0; j < lefts.length; j++) {
      if (lefts[j] < right && left < lefts[j] + sides[j]) base = Math.max(base, tops[j]);
    }
    const top = base + side;
    lefts.push(left);
    sides.push(side);
    tops.push(top);
    best = Math.max(best, top);
    answer.push(best);
  }
  return answer;
}
