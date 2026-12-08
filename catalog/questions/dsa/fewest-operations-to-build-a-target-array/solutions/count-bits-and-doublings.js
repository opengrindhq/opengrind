function minOperations(nums) {
  let adds = 0, longest = 0;
  for (const x of nums) {
    let t = x, bits = 0;
    while (t > 0) {
      adds += t & 1;
      t >>= 1;
      bits++;
    }
    longest = Math.max(longest, bits);
  }
  return adds + Math.max(longest - 1, 0);
}
