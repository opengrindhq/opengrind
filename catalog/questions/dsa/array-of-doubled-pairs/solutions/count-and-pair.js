function canReorderDoubled(arr) {
  const count = new Map();
  for (const x of arr) count.set(x, (count.get(x) || 0) + 1);
  // Smallest size first: no value left is small enough to have this one as its double.
  const values = [...count.keys()].sort((a, b) => Math.abs(a) - Math.abs(b));
  for (const value of values) {
    const copies = count.get(value) || 0;
    if (copies === 0) continue;
    const twice = 2 * value;
    const doubles = count.get(twice) || 0;
    if (doubles < copies) return false;
    count.set(twice, doubles - copies);
    count.set(value, 0);
  }
  return true;
}
