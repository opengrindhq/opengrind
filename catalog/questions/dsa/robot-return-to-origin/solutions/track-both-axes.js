function judgeCircle(moves) {
  let vertical = 0;
  let horizontal = 0;
  for (const move of moves) {
    if (move === "U") vertical++;
    else if (move === "D") vertical--;
    else if (move === "R") horizontal++;
    else if (move === "L") horizontal--;
  }
  return vertical === 0 && horizontal === 0;
}
