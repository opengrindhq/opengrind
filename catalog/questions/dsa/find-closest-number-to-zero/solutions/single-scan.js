function findClosestNumber(nums) {
  let best = nums[0];
  for (const x of nums) {
    const distance = Math.abs(x);
    const smallest = Math.abs(best);
    if (distance < smallest || (distance === smallest && x > best)) best = x;
  }
  return best;
}
