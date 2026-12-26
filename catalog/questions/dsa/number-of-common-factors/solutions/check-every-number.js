function commonFactors(a, b) {
  const smaller = Math.min(a, b);
  let count = 0;
  for (let x = 1; x <= smaller; x++) {
    const remainderA = a % x;
    const remainderB = b % x;
    if (remainderA === 0 && remainderB === 0) count++;
  }
  return count;
}
