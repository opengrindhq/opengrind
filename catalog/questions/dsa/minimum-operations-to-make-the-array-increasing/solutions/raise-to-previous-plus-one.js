function minOperations(nums) {
  let ops = 0;
  let prev = nums[0];
  for (let i = 1; i < nums.length; i++) {
    if (nums[i] <= prev) {
      const raised = prev + 1;
      const added = raised - nums[i];
      ops += added;
      prev = raised;
    } else {
      prev = nums[i];
    }
  }
  return ops;
}
