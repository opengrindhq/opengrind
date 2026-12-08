function findMaximumElegance(items, k) {
  const ordered = [...items].sort((a, b) => b[0] - a[0]);
  const seen = new Set();
  const dups = [];
  let total = 0;
  for (let i = 0; i < k; i++) {
    const [profit, cat] = ordered[i];
    total += profit;
    if (seen.has(cat)) dups.push(profit);
    else seen.add(cat);
  }
  let best = total + seen.size ** 2;
  for (let i = k; i < ordered.length && dups.length > 0; i++) {
    const [profit, cat] = ordered[i];
    if (seen.has(cat)) continue;
    seen.add(cat);
    total += profit - dups.pop();
    best = Math.max(best, total + seen.size ** 2);
  }
  return best;
}
