function minLengthAfterRemovals(nums) {
  const n = nums.length;
  // The list is sorted, so copies of a number sit side by side: find the longest run.
  let most = 1;
  let run = 1;
  for (let i = 1; i < n; i++) {
    run = nums[i] === nums[i - 1] ? run + 1 : 1;
    most = Math.max(most, run);
  }
  // A pair takes away at most one copy of the most common number, so each copy needs one of the others.
  if (2 * most > n) return 2 * most - n;
  return n % 2;
}
