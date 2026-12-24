function minSubArrayLen(target, nums) {
  let best = 0;
  for (let start = 0; start < nums.length; start++) {
    let total = 0;
    for (let end = start; end < nums.length; end++) {
      total += nums[end];
      if (total >= target) {
        const length = end - start + 1;
        if (best === 0 || length < best) {
          best = length;
        }
        break;
      }
    }
  }
  return best;
}
