function largestBalancedSum(nums) {
  const bestEndingAt = [];
  for (let i = 0; i < nums.length; i++) {
    let before = 0;
    for (let j = 0; j < i; j++) {
      const rise = nums[i] - nums[j];
      const distance = i - j;
      if (rise >= distance && bestEndingAt[j] > before) before = bestEndingAt[j];
    }
    bestEndingAt.push(nums[i] + before);
  }
  return bestEndingAt.reduce((a, b) => Math.max(a, b));
}
