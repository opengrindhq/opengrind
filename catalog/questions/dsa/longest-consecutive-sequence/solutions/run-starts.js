function longestConsecutive(nums) {
  const present = new Set(nums);
  let best = 0;
  for (const value of present) {
    if (present.has(value - 1)) continue;
    let length = 1;
    while (present.has(value + length)) length++;
    best = Math.max(best, length);
  }
  return best;
}
