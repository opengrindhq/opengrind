function frequencySort(nums) {
  const count = new Map();
  for (const v of nums) count.set(v, (count.get(v) || 0) + 1);
  return [...nums].sort((a, b) => count.get(a) - count.get(b) || b - a);
}
