function sumFourDivisors(nums) {
  let total = 0;
  for (const value of nums) {
    let divisorCount = 0;
    let divisorSum = 0;
    for (let low = 1; low * low <= value; low++) {
      const remainder = value % low;
      if (remainder === 0) {
        const high = value / low;
        divisorCount++;
        divisorSum += low;
        if (high !== low) {
          divisorCount++;
          divisorSum += high;
        }
      }
    }
    if (divisorCount === 4) total += divisorSum;
  }
  return total;
}
