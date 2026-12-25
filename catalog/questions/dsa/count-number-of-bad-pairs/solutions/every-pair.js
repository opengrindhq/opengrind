function countBadPairs(nums) {
  let bad = 0;
  const n = nums.length;
  for (let i = 0; i < n - 1; i++) {
    for (let j = i + 1; j < n; j++) {
      const positionGap = j - i;
      const valueGap = nums[j] - nums[i];
      if (positionGap !== valueGap) bad++;
    }
  }
  return bad;
}
