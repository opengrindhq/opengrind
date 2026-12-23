/**
 * @param {number} length
 * @param {number[]} price
 * @return {number}
 */
function maxProfit(length, price) {
  const best = new Array(length + 1).fill(0);  // best[size] is the most money a rod of `size` inches can make
  for (let size = 1; size <= length; size++) {
    for (let k = 1; k <= size; k++) {  // k is the length of the first piece
      const rest = size - k;
      const first = price[k - 1];
      const total = first + best[rest];  // rest is shorter, so best[rest] is final
      best[size] = Math.max(best[size], total);
    }
  }
  return best[length];
}
