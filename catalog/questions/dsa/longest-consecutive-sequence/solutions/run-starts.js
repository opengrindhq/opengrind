/**
 * @param {number[]} nums
 * @return {number}
 */
function longestConsecutive(nums) {
  const present = new Set(nums); // every value, once
  let best = 0;
  for (const value of present) {
    const before = value - 1;
    const starts = !present.has(before); // nothing just below: a run starts at value
    if (!starts) continue;
    let length = 1;
    let after = value + 1;
    while (present.has(after)) {
      length++;
      after++;
    }
    best = Math.max(best, length);
  }
  return best;
}
