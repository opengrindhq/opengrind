function numEquivDominoPairs(dominoes) {
  const counts = new Array(100).fill(0);
  let total = 0;
  for (const [a, b] of dominoes) {
    const small = Math.min(a, b);
    const large = Math.max(a, b);
    const key = small * 10 + large; // 2 and 5 become 25
    const before = counts[key];
    total += before;
    counts[key] = before + 1;
  }
  return total;
}
