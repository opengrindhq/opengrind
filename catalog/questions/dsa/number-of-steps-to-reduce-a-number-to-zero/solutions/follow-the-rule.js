function numberOfSteps(num) {
  let steps = 0;
  while (num > 0) {
    const remainder = num % 2;  // 0 when num is even, 1 when it is odd
    if (remainder === 0) num = Math.floor(num / 2);
    else num -= 1;
    steps++;
  }
  return steps;
}
