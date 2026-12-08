function sumFourDivisors(nums) {
  const limit = Math.max(...nums);
  const count = new Array(limit + 1).fill(0);
  const sum = new Array(limit + 1).fill(0);
  for (let d = 1; d <= limit; d++) {
    for (let multiple = d; multiple <= limit; multiple += d) {
      count[multiple]++;
      sum[multiple] += d;
    }
  }
  let total = 0;
  for (const value of nums) {
    if (count[value] === 4) total += sum[value];
  }
  return total;
}
