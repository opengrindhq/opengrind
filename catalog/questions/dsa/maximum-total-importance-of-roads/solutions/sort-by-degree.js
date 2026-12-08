function maximumImportance(n, roads) {
  const degree = new Array(n).fill(0);
  for (const [a, b] of roads) {
    degree[a]++;
    degree[b]++;
  }
  const order = Array.from({ length: n }, (_, i) => i).sort((x, y) => degree[x] - degree[y]);
  let total = 0;
  order.forEach((city, i) => {
    total += (i + 1) * degree[city];
  });
  return total;
}
