function maxCoins(piles) {
  piles.sort((a, b) => a - b);
  let total = 0;
  const n = Math.floor(piles.length / 3);
  for (let i = n; i < piles.length; i += 2) {
    total += piles[i];
  }
  return total;
}
