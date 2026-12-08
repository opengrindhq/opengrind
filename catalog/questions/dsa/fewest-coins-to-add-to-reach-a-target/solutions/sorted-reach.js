function fewestCoinsToAdd(coins, target) {
  const sorted = [...coins].sort((a, b) => a - b);
  let reach = 0;
  let added = 0;
  let i = 0;
  while (reach < target) {
    if (i < sorted.length && sorted[i] <= reach + 1) {
      reach += sorted[i];
      i++;
    } else {
      reach += reach + 1;
      added++;
    }
  }
  return added;
}
