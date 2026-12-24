function smallestDistancePair(nums, k) {
  const n = nums.length;
  const gaps = [];
  for (let i = 0; i < n; i++) {
    const first = nums[i];
    for (let j = i + 1; j < n; j++) gaps.push(Math.abs(first - nums[j]));
  }
  const ordered = [...gaps].sort((x, y) => x - y);
  const position = k - 1;  // places count from 1, positions from 0
  return ordered[position];
}
