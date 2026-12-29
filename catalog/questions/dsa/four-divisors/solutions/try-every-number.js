function sumFourDivisors(nums) {
  let total = 0;
  for (const value of nums) {
    const divisors = [];
    for (let d = 1; d <= value; d++) {
      if (value % d === 0) divisors.push(d);
    }
    let divisorSum = 0;
    for (const d of divisors) divisorSum += d;
    if (divisors.length === 4) total += divisorSum;
  }
  return total;
}
