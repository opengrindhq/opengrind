function canDistribute(nums, quantity) {
  const stock = new Map(); // copies left of each value
  for (const x of nums) {
    stock.set(x, (stock.get(x) || 0) + 1);
  }
  const orders = [...quantity].sort((a, b) => b - a);

  function place(i) {
    if (i === orders.length) {
      return true;
    }
    const tried = new Set();
    for (const [value, have] of stock) {
      // Values with the same copies left are interchangeable: try each count once.
      if (have >= orders[i] && !tried.has(have)) {
        tried.add(have);
        stock.set(value, have - orders[i]);
        if (place(i + 1)) {
          return true;
        }
        stock.set(value, have);
      }
    }
    return false;
  }

  return place(0);
}
