function minimumSum(n, k) {
  const taken = new Set();
  let total = 0;
  let need = n;
  let x = 1;
  while (need > 0) {
    const partner = k - x; // the only number that adds up to k with x
    if (!taken.has(partner)) {
      taken.add(x);
      total += x;
      need--;
    }
    x++;
  }
  return total;
}
