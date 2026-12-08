function startingMoney(transactions) {
  let totalLoss = 0;
  let bestCover = 0;
  for (const [cost, cashback] of transactions) {
    totalLoss += Math.max(0, cost - cashback);
    bestCover = Math.max(bestCover, Math.min(cost, cashback));
  }
  return totalLoss + bestCover;
}
