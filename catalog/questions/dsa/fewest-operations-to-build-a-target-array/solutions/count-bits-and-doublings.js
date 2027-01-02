function minOperations(nums) {
  let adds = 0, longest = 0;
  for (const x of nums) {
    let ones = 0, digits = 0;
    for (let rest = x; rest > 0; rest >>= 1) {
      ones += rest & 1;
      digits++;
    }
    adds += ones;
    longest = Math.max(longest, digits);
  }
  // Doubling acts on the whole array, so only the longest number sets how many doublings are needed.
  const doublings = Math.max(longest - 1, 0);
  return adds + doublings;
}
