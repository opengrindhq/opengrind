function minimizeArrayValue(nums) {
  let low = 0, high = 0;
  for (const value of nums) {
    high = Math.max(high, value);
  }
  while (low < high) {
    const mid = Math.floor((low + high) / 2);
    let total = 0;
    let fits = true;
    for (let size = 1; size <= nums.length; size++) {
      total += nums[size - 1];
      const room = mid * size; // the most the first `size` values may hold between them
      if (total > room) {
        fits = false;
        break;
      }
    }
    if (fits) {
      high = mid; // mid fits, so every higher target does too; mid may still be the lowest
    } else {
      low = mid + 1; // mid is too low, so every lower target is too
    }
  }
  return low;
}
