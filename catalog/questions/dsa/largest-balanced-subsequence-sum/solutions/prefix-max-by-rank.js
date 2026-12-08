function largestBalancedSum(nums) {
  const n = nums.length;
  const adjusted = nums.map((v, i) => v - i);
  const keys = [...new Set(adjusted)].sort((a, b) => a - b);
  const size = keys.length;
  const rankOf = new Map(keys.map((k, idx) => [k, idx + 1]));
  const none = -Infinity;
  const tree = new Array(size + 1).fill(none);
  let answer = -Infinity;
  for (let i = 0; i < n; i++) {
    const rank = rankOf.get(adjusted[i]);
    let before = none;
    for (let j = rank; j > 0; j -= j & -j) before = Math.max(before, tree[j]);
    const total = nums[i] + Math.max(0, before);
    for (let j = rank; j <= size; j += j & -j) tree[j] = Math.max(tree[j], total);
    answer = Math.max(answer, total);
  }
  return answer;
}
