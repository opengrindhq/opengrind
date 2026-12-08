/**
 * @param {number[]} nums
 * @return {number}
 */
function maxOperations(nums) {
  const n = nums.length;
  let best = 0;
  const scores = new Set([nums[0] + nums[1], nums[n - 2] + nums[n - 1], nums[0] + nums[n - 1]]);
  for (const score of scores) {
    let prev = new Array(n + 1).fill(0);
    for (let length = 2 + (n % 2); length <= n; length += 2) {
      const cur = new Array(n + 1).fill(0);
      for (let left = 0; left + length <= n; left++) {
        const right = left + length - 1;
        let count = 0;
        if (nums[left] + nums[left + 1] === score) count = Math.max(count, 1 + prev[left + 2]);
        if (nums[right - 1] + nums[right] === score) count = Math.max(count, 1 + prev[left]);
        if (nums[left] + nums[right] === score) count = Math.max(count, 1 + prev[left + 1]);
        cur[left] = count;
      }
      prev = cur;
    }
    best = Math.max(best, prev[0]);
  }
  return best;
}
