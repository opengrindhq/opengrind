function shuffle(nums, n) {
  const result = [];
  for (let i = 0; i < n; i++) {
    const partner = n + i;
    result.push(nums[i], nums[partner]);
  }
  return result;
}
