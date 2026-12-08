function numberOfSteps(num) {
  let steps = 0;
  while (num > 0) {
    if (num % 2 === 0) num = Math.floor(num / 2);
    else num -= 1;
    steps++;
  }
  return steps;
}
