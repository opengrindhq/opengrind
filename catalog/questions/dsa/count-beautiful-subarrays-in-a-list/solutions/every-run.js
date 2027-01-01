function beautifulSubarrays(nums) {
  let count = 0;
  for (let start = 0; start < nums.length; start++) {
    let running = 0;
    for (let end = start; end < nums.length; end++) {
      running ^= nums[end]; // the XOR of the run from start to end
      if (running === 0) count++;
    }
  }
  return count;
}
