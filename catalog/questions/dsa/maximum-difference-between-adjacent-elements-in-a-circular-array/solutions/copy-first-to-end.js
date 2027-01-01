function maxAdjacentDistance(nums) {
  const line = [...nums, nums[0]]; // the first number again, so the last one has a next
  let best = 0;
  for (let i = 0; i < nums.length; i++) {
    const gap = Math.abs(line[i] - line[i + 1]);
    best = Math.max(best, gap);
  }
  return best;
}
