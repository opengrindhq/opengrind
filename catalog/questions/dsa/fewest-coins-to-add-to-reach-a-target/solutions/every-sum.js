function fewestCoinsToAdd(coins, target) {
  // `sums` holds every total from 0 to target that some group of the coins makes.
  const sums = new Set([0]);
  let missing = 1;
  let added = 0;
  let i = 0;
  while (i < coins.length || missing <= target) {
    let coin;
    if (i < coins.length) {
      coin = coins[i];
      i++;
    } else {
      coin = missing;
      added++;
    }
    for (const s of [...sums]) {
      if (s + coin <= target) sums.add(s + coin);
    }
    while (sums.has(missing)) missing++;
  }
  return added;
}
