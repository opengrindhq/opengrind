function isGood(nums) {
  const n = Math.max(...nums);
  if (nums.length !== n + 1) return false;
  const counts = new Array(n + 1).fill(0);
  for (const x of nums) counts[x]++;
  for (let v = 1; v < n; v++) {
    if (counts[v] !== 1) return false;
  }
  return counts[n] === 2;
}
