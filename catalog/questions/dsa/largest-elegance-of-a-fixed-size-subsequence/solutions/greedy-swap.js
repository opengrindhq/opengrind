function findMaximumElegance(items, k) {
  const ordered = [...items].sort((a, b) => b[0] - a[0]);
  const seen = new Set();
  // Profits of taken items whose category was already covered. The smallest is last.
  const dups = [];
  let total = 0;
  for (let i = 0; i < k; i++) {
    const [profit, cat] = ordered[i];
    total += profit;
    if (seen.has(cat)) dups.push(profit);
    else seen.add(cat);
  }
  const topK = total + seen.size ** 2;
  let best = topK;
  for (let i = k; i < ordered.length && dups.length > 0; i++) {
    const [profit, cat] = ordered[i];
    if (seen.has(cat)) continue;
    // Swap the smallest repeat for an item that brings a new category.
    seen.add(cat);
    const givenUp = dups.pop();
    total += profit - givenUp;
    const elegance = total + seen.size ** 2;
    best = Math.max(best, elegance);
  }
  return best;
}
