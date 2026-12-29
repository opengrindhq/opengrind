function startingMoney(transactions) {
  let totalLoss = 0;
  let bestCover = 0;
  for (const [cost, cashback] of transactions) {
    const loss = Math.max(0, cost - cashback); // gone for good
    const cover = Math.min(cost, cashback); // needed on hand, then paid back
    totalLoss += loss;
    bestCover = Math.max(bestCover, cover);
  }
  return totalLoss + bestCover;
}
