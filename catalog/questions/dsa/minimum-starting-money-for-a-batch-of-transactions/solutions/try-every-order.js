function startingMoney(transactions) {
  const order = new Array(transactions.length);
  const used = new Array(transactions.length).fill(false);
  let most = 0;

  function needed() {
    const before = []; // how far down the money is before each transaction; negative means up
    const starts = []; // the starting money each transaction asks for
    let down = 0;
    for (const [cost, cashback] of order) {
      before.push(down);
      starts.push(down + cost);
      down += cost - cashback;
    }
    return Math.max(...starts);
  }

  function place(spot) {
    if (spot === transactions.length) {
      most = Math.max(most, needed());
      return;
    }
    for (let i = 0; i < transactions.length; i++) {
      if (used[i]) continue;
      used[i] = true;
      order[spot] = transactions[i];
      place(spot + 1);
      used[i] = false;
    }
  }

  place(0);
  return most;
}
