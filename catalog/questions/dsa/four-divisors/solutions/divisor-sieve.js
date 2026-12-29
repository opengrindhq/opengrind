function sumFourDivisors(nums) {
  const limit = Math.max(...nums);
  const divisorCount = new Array(limit + 1).fill(0);
  const divisorSum = new Array(limit + 1).fill(0);
  for (let d = 1; d <= limit; d++) {
    for (let multiple = d; multiple <= limit; multiple += d) {
      divisorCount[multiple]++;
      divisorSum[multiple] += d;
    }
  }
  let total = 0;
  for (const value of nums) {
    if (divisorCount[value] === 4) total += divisorSum[value];
  }
  return total;
}
