function maxCoins(piles) {
  const arr = [...piles];
  let total = 0;
  const rounds = Math.floor(arr.length / 3);

  for (let r = 0; r < rounds; r++) {
    const mx1 = arr.reduce((a, b) => Math.max(a, b)); // the first participant's pile
    arr.splice(arr.indexOf(mx1), 1);
    const mx2 = arr.reduce((a, b) => Math.max(a, b)); // yours
    arr.splice(arr.indexOf(mx2), 1);
    total += mx2;
    const mn = arr.reduce((a, b) => Math.min(a, b)); // the third participant's pile
    arr.splice(arr.indexOf(mn), 1);
  }

  return total;
}
