function sumGame(num) {
  const half = num.length / 2;
  let leftSum = 0;
  let rightSum = 0;
  let leftMarks = 0;
  let rightMarks = 0;
  for (let i = 0; i < num.length; i++) {
    const c = num[i];
    if (i < half) {
      if (c === "?") {
        leftMarks++;
      } else {
        leftSum += Number(c);
      }
    } else if (c === "?") {
      rightMarks++;
    } else {
      rightSum += Number(c);
    }
  }
  if ((leftMarks + rightMarks) % 2 === 1) {
    return true;
  }
  const sumSide = 2 * (leftSum - rightSum);
  const markSide = 9 * (rightMarks - leftMarks);
  return sumSide !== markSide;
}
