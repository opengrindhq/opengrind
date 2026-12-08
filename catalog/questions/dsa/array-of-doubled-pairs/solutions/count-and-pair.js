function canReorderDoubled(arr) {
  const count = new Map();
  for (const x of arr) count.set(x, (count.get(x) || 0) + 1);
  const get = (value) => count.get(value) || 0;
  const values = [...count.keys()].sort((a, b) => Math.abs(a) - Math.abs(b));
  for (const value of values) {
    const here = get(value);
    if (here === 0) continue;
    const twice = get(2 * value);
    if (twice < here) return false;
    count.set(2 * value, twice - here);
    count.set(value, 0);
  }
  return true;
}
