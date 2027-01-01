function findValueOfPartition(nums) {
  const ordered = [...nums].sort((a, b) => a - b);
  let best = Infinity;
  for (let i = 1; i < ordered.length; i++) {
    const low = ordered[i - 1];
    const high = ordered[i];
    const gap = high - low;
    best = Math.min(best, gap);
  }
  return best;
}
