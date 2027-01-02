/**
 * @param {number[]} nums
 * @return {number}
 */
function longestShrinkingSubsequence(nums) {
  const n = nums.length;
  // length[i][j]: longest chain whose last two picks are positions i and j.
  const length = Array.from({ length: n }, () => new Array(n).fill(0));
  let answer = Math.min(n, 2);
  for (let j = 0; j < n; j++) {
    for (let i = 0; i < j; i++) {
      const gap = Math.abs(nums[j] - nums[i]);
      let chain = 2;
      for (let k = 0; k < i; k++) {
        if (Math.abs(nums[i] - nums[k]) >= gap) chain = Math.max(chain, length[k][i] + 1);
      }
      length[i][j] = chain;
      answer = Math.max(answer, chain);
    }
  }
  return answer;
}
