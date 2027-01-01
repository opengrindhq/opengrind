function returnToBoundaryCount(nums) {
  let count = 0;
  for (let made = 1; made <= nums.length; made++) {
    let position = 0;
    // Walk the first `made` moves again from the boundary.
    for (let i = 0; i < made; i++) {
      position += nums[i];
    }
    if (position === 0) count++;
  }
  return count;
}
