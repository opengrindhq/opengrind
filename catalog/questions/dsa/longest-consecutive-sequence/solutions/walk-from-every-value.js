/**
 * @param {number[]} nums
 * @return {number}
 */
function longestConsecutive(nums) {
  const present = new Set(nums); // every value, once
  let best = 0;
  for (const value of present) {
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
