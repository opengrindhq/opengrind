function beautifulSubarrays(nums) {
  const seen = new Map([[0, 1]]);
  let running = 0;
  let count = 0;
  for (const x of nums) {
    running ^= x;
    const before = seen.get(running) || 0;
    count += before;
    seen.set(running, before + 1);
  }
  return count;
}
