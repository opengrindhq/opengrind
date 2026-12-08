function isSameAfterReversals(num) {
  let first = 0;
  for (let x = num; x > 0; x = Math.floor(x / 10)) {
    first = first * 10 + (x % 10);
  }
  let second = 0;
  for (let x = first; x > 0; x = Math.floor(x / 10)) {
    second = second * 10 + (x % 10);
  }
  return second === num;
}
