function maximumImportance(n, roads) {
  const degree = new Array(n).fill(0);
  for (const [a, b] of roads) {
    degree[a]++;
    degree[b]++;
  }
  // Cities in increasing order of roads; the city with the most roads takes the largest value.
  const order = Array.from({ length: n }, (_, i) => i).sort((x, y) => degree[x] - degree[y]);
  let total = 0;
  for (let value = 1; value <= n; value++) {
    const city = order[value - 1];
    const added = value * degree[city];
    total += added;
  }
  return total;
}
