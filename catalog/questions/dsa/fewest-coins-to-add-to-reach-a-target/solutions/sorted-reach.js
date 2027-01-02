function fewestCoinsToAdd(coins, target) {
  const ordered = [...coins].sort((a, b) => a - b);
  // Every amount from 1 up to `reach` can be made.
  let reach = 0;
  let added = 0;
  let i = 0;
  while (reach < target) {
    const missing = reach + 1;
    let coin;
    if (i < ordered.length && ordered[i] <= missing) {
      coin = ordered[i];
      i++;
    } else {
      coin = missing;
      added++;
    }
    reach += coin;
  }
  return added;
}
