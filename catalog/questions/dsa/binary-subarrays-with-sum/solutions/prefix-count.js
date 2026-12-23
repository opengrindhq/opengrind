function numSubarraysWithSum(nums, goal) {
  const seen = new Map([[0, 1]]);
  let prefix = 0, answer = 0;
  for (const x of nums) {
    prefix += x;
    const need = prefix - goal;  // the total just before a stretch that ends here and sums to goal
    const found = seen.get(need) || 0;
    answer += found;
    seen.set(prefix, (seen.get(prefix) || 0) + 1);
  }
  return answer;
}
