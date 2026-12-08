function bestHand(ranks, suits) {
  if (new Set(suits).size === 1) return "Flush";
  const counts = new Map();
  let most = 0;
  for (const rank of ranks) {
    const count = (counts.get(rank) || 0) + 1;
    counts.set(rank, count);
    most = Math.max(most, count);
  }
  if (most >= 3) return "Three of a Kind";
  if (most === 2) return "Pair";
  return "High Card";
}
