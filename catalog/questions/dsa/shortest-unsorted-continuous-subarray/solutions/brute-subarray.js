/**
 * @param {number[]} nums
 * @return {number}
 */
function findUnsortedSubarray(nums) {
  const n = nums.length;
  const target = [...nums].sort((a, b) => a - b);
  const matches = (list) => list.every((value, at) => value === target[at]);
  if (matches(nums)) return 0;
  let best = n;
  for (let i = 0; i < n; i++) {
    for (let j = i; j < n; j++) {
      if (j - i + 1 >= best) continue;
      const middle = nums.slice(i, j + 1).sort((a, b) => a - b);
      const candidate = [...nums.slice(0, i), ...middle, ...nums.slice(j + 1)];
      if (matches(candidate)) best = j - i + 1;
    }
  }
  return best;
}
