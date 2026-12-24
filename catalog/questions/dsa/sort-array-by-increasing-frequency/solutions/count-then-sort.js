function frequencySort(nums) {
  const count = new Map();
  for (const v of nums) {
    const copies = (count.get(v) || 0) + 1;
    count.set(v, copies);
  }
  // Rarer values first; on equal counts, the larger value first.
  const ranked = [...nums].sort((a, b) => {
    if (count.get(a) !== count.get(b)) return count.get(a) - count.get(b);
    return b - a;
  });
  return ranked;
}
