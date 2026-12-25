function maxCoins(piles) {
  piles.sort((a, b) => a - b);
  let total = 0;
  const n = Math.floor(piles.length / 3);
  // The n smallest piles go to the third participant.
  for (let i = n; i < piles.length; i += 2) {
    const yours = piles[i]; // the next pile up goes to the first participant
    total += yours;
  }
  return total;
}
