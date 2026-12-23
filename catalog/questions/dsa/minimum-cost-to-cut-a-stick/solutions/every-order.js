/**
 * @param {number} n
 * @param {number[]} cuts
 * @return {number}
 */
function minCost(n, cuts) {
  const order = [...cuts];
  let best = Infinity;

  function costOf() {
    const pieces = [[0, n]];
    let total = 0;
    for (const cut of order) {
      for (let index = 0; index < pieces.length; index++) {
        const [start, end] = pieces[index];
        if (start < cut && cut < end) {
          const length = end - start;
          total += length;
          pieces.splice(index, 1, [start, cut], [cut, end]);
          break;
        }
      }
    }
    return total;
  }

  // Puts each cut that is left at place `at`, then fills the places after it.
  function tryOrders(at) {
    if (at === order.length) {
      best = Math.min(best, costOf());
      return;
    }
    for (let i = at; i < order.length; i++) {
      [order[at], order[i]] = [order[i], order[at]];
      tryOrders(at + 1);
      [order[at], order[i]] = [order[i], order[at]];
    }
  }

  tryOrders(0);
  return best;
}
