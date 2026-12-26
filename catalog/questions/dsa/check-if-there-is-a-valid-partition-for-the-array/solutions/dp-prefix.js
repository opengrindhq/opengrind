function validPartition(nums) {
  const n = nums.length;
  // can[i] is true when the first i values can be cut into good pieces.
  const can = new Array(n + 1).fill(false);
  can[0] = true;
  for (let end = 2; end <= n; end++) {
    if (can[end - 2] && nums[end - 1] === nums[end - 2]) can[end] = true;
    if (end >= 3 && can[end - 3]) {
      const a = nums[end - 3], b = nums[end - 2], c = nums[end - 1];
      if ((a === b && b === c) || (b === a + 1 && c === b + 1)) can[end] = true;
    }
  }
  return can[n];
}
