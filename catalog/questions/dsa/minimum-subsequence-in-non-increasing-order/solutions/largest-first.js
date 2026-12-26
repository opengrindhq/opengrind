function minSubsequence(nums) {
  const total = nums.reduce((sum, value) => sum + value, 0);
  const ordered = [...nums].sort((a, b) => b - a);
  const picked = [];
  let kept = 0;
  for (const value of ordered) {
    picked.push(value);
    kept += value;
    const rest = total - kept;
    if (kept > rest) {
      break;
    }
  }
  return picked;
}
