function findXSum(nums, k, x) {
  const answer = [];
  for (let start = 0; start + k <= nums.length; start++) {
    const counts = new Map();
    for (let i = start; i < start + k; i++) {
      const value = nums[i];
      const copies = (counts.get(value) || 0) + 1;
      counts.set(value, copies);
    }
    // Higher count first; on a tie, the bigger value first.
    const ranked = [...counts.keys()].sort((a, b) => (counts.get(b) - counts.get(a)) || (b - a));
    let total = 0;
    for (const value of ranked.slice(0, x)) {
      total += value * counts.get(value);
    }
    answer.push(total);
  }
  return answer;
}
