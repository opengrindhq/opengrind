/**
 * @param {number[]} nums
 * @return {number}
 */
function longestConsecutive(nums) {
  const ordered = [...new Set(nums)].sort((a, b) => a - b); // every value once, smallest first
  let best = 0;
  let run = 0;
  let previous = null;
  for (const value of ordered) {
    if (previous !== null && value === previous + 1) {
      run++;
    } else {
      run = 1;
    }
    best = Math.max(best, run);
    previous = value;
  }
  return best;
}
