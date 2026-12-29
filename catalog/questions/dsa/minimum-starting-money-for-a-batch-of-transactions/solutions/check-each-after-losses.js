function startingMoney(transactions) {
  const n = transactions.length;
  const losses = transactions.map(([cost, cashback]) => Math.max(0, cost - cashback));
  let most = 0;
  for (let i = 0; i < n; i++) {
    let lostBefore = 0; // every other loss, all of them before transaction i
    for (let j = 0; j < n; j++) {
      if (j !== i) lostBefore += losses[j];
    }
    const cost = transactions[i][0];
    const need = lostBefore + cost;
    most = Math.max(most, need);
  }
  return most;
}
