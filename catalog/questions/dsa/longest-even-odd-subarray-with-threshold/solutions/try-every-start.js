function longestAlternatingSubarray(nums, threshold) {
  let best = 0;
  const n = nums.length;
  for (let l = 0; l < n; l++) {
    const starts = nums[l] % 2 === 0 && nums[l] <= threshold;
    if (!starts) {
      continue;
    }
    let length = 1;
    for (let r = l + 1; r < n; r++) {
      if (nums[r] > threshold || nums[r] % 2 === nums[r - 1] % 2) {
        break;
      }
      length++;
    }
    best = Math.max(best, length);
  }
  return best;
}
