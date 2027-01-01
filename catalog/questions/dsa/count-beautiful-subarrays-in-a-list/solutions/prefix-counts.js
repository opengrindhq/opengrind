function beautifulSubarrays(nums) {
  const seen = new Map([[0, 1]]); // how many times each running XOR came up; the empty start counts once
  let running = 0;
  let count = 0;
  for (const x of nums) {
    running ^= x;
    const found = seen.get(running) || 0;
    count += found;
    seen.set(running, found + 1);
  }
  return count;
}
