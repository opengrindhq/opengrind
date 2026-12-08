function judgeCircle(moves) {
  let vertical = 0;
  let horizontal = 0;
  for (const c of moves) {
    if (c === "U") vertical++;
    else if (c === "D") vertical--;
    else if (c === "R") horizontal++;
    else if (c === "L") horizontal--;
  }
  return vertical === 0 && horizontal === 0;
}
