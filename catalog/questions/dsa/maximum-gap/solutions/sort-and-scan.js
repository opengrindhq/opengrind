function maximumGap(nums) {
  const ordered = [...nums].sort((a, b) => a - b);
  let best = 0;
  for (let i = 1; i < ordered.length; i++) {
    const left = ordered[i - 1];
    const right = ordered[i];
    const gap = right - left;
    best = Math.max(best, gap);
  }
  return best;
}
