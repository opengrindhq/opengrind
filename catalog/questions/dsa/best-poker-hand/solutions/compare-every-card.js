function bestHand(ranks, suits) {
  if (new Set(suits).size === 1) return "Flush";
  let most = 0;
  for (const rank of ranks) {
    let count = 0;
    for (const other of ranks) { // read all the cards again, this one included
      if (other === rank) count++;
    }
    most = Math.max(most, count);
  }
  if (most >= 3) return "Three of a Kind";
  if (most === 2) return "Pair";
  return "High Card";
}
