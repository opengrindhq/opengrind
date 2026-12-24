function mctFromLeafValues(arr) {
  // Cheapest tree over the leaves at positions i through j.
  function best(i, j) {
    if (i === j) return 0;
    let cheapest = Infinity;
    for (let k = i; k < j; k++) {
      // The root splits the leaves after position k.
      const before = best(i, k);
      const after = best(k + 1, j);
      const left = Math.max(...arr.slice(i, k + 1));
      const right = Math.max(...arr.slice(k + 1, j + 1));
      const join = left * right;
      const total = before + after + join;
      cheapest = Math.min(cheapest, total);
    }
    return cheapest;
  }
  const least = best(0, arr.length - 1);
  return least;
}
