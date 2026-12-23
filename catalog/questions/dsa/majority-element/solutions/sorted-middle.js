function majorityElement(nums) {
  const ordered = [...nums].sort((a, b) => a - b);
  const middle = Math.floor(nums.length / 2);
  return ordered[middle];
}
