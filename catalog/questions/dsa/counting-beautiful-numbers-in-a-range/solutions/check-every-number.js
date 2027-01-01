function beautifulNumbers(l, r) {
  let count = 0;
  for (let x = l; x <= r; x++) {
    let digitSum = 0;
    let product = 1;
    let rest = x;
    while (rest > 0) {
      digitSum += rest % 10;
      product *= rest % 10;
      rest = Math.floor(rest / 10);
    }
    const remainder = product % digitSum;
    if (remainder === 0) count++;
  }
  return count;
}
