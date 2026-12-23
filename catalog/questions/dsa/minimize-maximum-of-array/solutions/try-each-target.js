function minimizeArrayValue(nums) {
  let target = 0;
  while (true) {
    let total = 0;
    let fits = true;
    for (let size = 1; size <= nums.length; size++) {
      total += nums[size - 1];
      const room = target * size; // the most the first `size` values may hold between them
      if (total > room) {
        fits = false;
        break;
      }
    }
    if (fits) return target;
    target++;
  }
}
