function maxSubarraySumCircular(nums) {
  const n = nums.length;
  let best = nums[0];
  for (let start = 0; start < n; start++) {
    let total = 0;
    let fromHere = nums[start];  // the largest total of a run from this start
    for (let length = 0; length < n; length++) {
      const end = (start + length) % n; // past the last number, carry on at the first
      total += nums[end];
      fromHere = Math.max(fromHere, total);
    }
    best = Math.max(best, fromHere);
  }
  return best;
}
