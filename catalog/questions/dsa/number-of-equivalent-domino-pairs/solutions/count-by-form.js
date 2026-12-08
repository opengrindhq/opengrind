function numEquivDominoPairs(dominoes) {
  const counts = new Array(100).fill(0);
  let total = 0;
  for (const [a, b] of dominoes) {
    const key = Math.min(a, b) * 10 + Math.max(a, b);
    total += counts[key];
    counts[key]++;
  }
  return total;
}
