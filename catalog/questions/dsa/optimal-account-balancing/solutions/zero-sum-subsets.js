/**
 * @param {number[][]} transactions
 * @return {number}
 */
function minTransactions(transactions) {
  const balance = new Array(12).fill(0);
  for (const [giver, receiver, amount] of transactions) {
    balance[giver] -= amount;
    balance[receiver] += amount;
  }
  const debts = balance.filter((b) => b !== 0);
  const k = debts.length;
  const size = 1 << k;
  const everyone = size - 1;
  const total = new Array(size).fill(0);
  const best = new Array(size).fill(0);
  for (let mask = 1; mask < size; mask++) {
    const low = mask & -mask;
    total[mask] = total[mask ^ low] + debts[31 - Math.clz32(low)];
  }
  for (let mask = 1; mask < size; mask++) {
    for (let i = 0; i < k; i++) {
      if ((mask >> i) & 1) {
        const smaller = mask ^ (1 << i);
        if (best[smaller] > best[mask]) best[mask] = best[smaller];
      }
    }
    if (total[mask] === 0) best[mask] += 1;
  }
  return k - best[everyone];
}
