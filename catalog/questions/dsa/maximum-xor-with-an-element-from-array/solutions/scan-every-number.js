/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function maximizeXor(nums, queries) {
  const answer = [];
  for (const [x, limit] of queries) {
    let best = -1;
    for (const v of nums) {
      if (v <= limit) {
        const result = v ^ x;
        best = Math.max(best, result);
      }
    }
    answer.push(best);
  }
  return answer;
}
