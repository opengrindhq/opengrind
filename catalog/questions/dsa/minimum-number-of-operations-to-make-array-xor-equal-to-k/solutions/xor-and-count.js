function minOperations(nums, k) {
  let diff = k;
  for (const x of nums) diff ^= x;
  let count = 0;
  while (diff) {
    diff &= diff - 1;
    count++;
  }
  return count;
}
