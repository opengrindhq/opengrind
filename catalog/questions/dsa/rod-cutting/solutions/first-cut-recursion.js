/**
 * @param {number} length
 * @param {number[]} price
 * @return {number}
 */
function maxProfit(length, price) {
  // The most money a rod of `size` inches can make.
  function sell(size) {
    if (size === 0) {
      return 0;
    }
    let most = 0;
    for (let k = 1; k <= size; k++) {  // k is the length of the first piece
      const rest = size - k;
      const first = price[k - 1];
      const after = sell(rest);  // the most the rest can make
      const total = first + after;
      most = Math.max(most, total);
    }
    return most;
  }
  return sell(length);
}
