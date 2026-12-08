function maxGoodNumber(nums) {
  const orders = [[0, 1, 2], [0, 2, 1], [1, 0, 2], [1, 2, 0], [2, 0, 1], [2, 1, 0]];
  let best = 0;
  for (const order of orders) {
    const joined = order.map((idx) => nums[idx].toString(2)).join("");
    best = Math.max(best, parseInt(joined, 2));
  }
  return best;
}
