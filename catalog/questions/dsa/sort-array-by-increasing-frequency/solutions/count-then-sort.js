function frequencySort(nums) {
  const count = new Map();
  for (const v of nums) count.set(v, (count.get(v) || 0) + 1);
  // Rarer values first; on equal counts, the larger value first.
  const ranked = [...nums].sort((a, b) => {
    if (count.get(a) !== count.get(b)) return count.get(a) - count.get(b);
    return b - a;
  });
  return ranked;
}
