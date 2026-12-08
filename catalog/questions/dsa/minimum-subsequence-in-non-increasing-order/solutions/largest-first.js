function minSubsequence(nums) {
  const total = nums.reduce((sum, value) => sum + value, 0);
  const ordered = [...nums].sort((a, b) => b - a);
  const picked = [];
  let running = 0;
  for (const value of ordered) {
    picked.push(value);
    running += value;
    if (running > total - running) {
      break;
    }
  }
  return picked;
}
