function maxProfit(length, price) {
  const best = new Array(length + 1).fill(0);
  for (let size = 1; size <= length; size++) {
    for (let k = 1; k <= size; k++) {
      best[size] = Math.max(best[size], price[k - 1] + best[size - k]);
    }
  }
  return best[length];
}
