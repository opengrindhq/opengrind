function solveEquation(equation) {
  const [leftSide, rightSide] = equation.split("=");
  const [leftX, leftPlain] = readSide(leftSide);
  const [rightX, rightPlain] = readSide(rightSide);
  const xCoef = leftX - rightX;
  const plain = rightPlain - leftPlain;
  if (xCoef === 0) return plain === 0 ? "Infinite solutions" : "No solution";
  return "x=" + plain / xCoef;
}

// Returns the x total and the plain total of one side, in that order.
function readSide(side) {
  let xTotal = 0;
  let plainTotal = 0;
  let i = 0;
  while (i < side.length) {
    let sign = 1;
    if (side[i] === "+" || side[i] === "-") {
      if (side[i] === "-") sign = -1;
      i++;
    }
    const start = i;
    while (i < side.length && side[i] >= "0" && side[i] <= "9") i++;
    const value = i > start ? Number(side.slice(start, i)) : 1;
    if (side[i] === "x") {
      xTotal += sign * value;
      i++;
    } else {
      plainTotal += sign * value;
    }
  }
  return [xTotal, plainTotal];
}
