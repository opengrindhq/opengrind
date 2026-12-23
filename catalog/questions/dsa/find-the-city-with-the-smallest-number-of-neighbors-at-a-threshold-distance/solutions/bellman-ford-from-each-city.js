function findTheCity(n, edges, distanceThreshold) {
  const INF = Infinity;
  let bestCity = -1;
  let bestCount = n;
  for (let src = 0; src < n; src++) {
    const dist = Array(n).fill(INF);
    dist[src] = 0;
    // Relax every road, n - 1 rounds, so every shortest trip from src is found.
    for (let pass = 0; pass < n - 1; pass++) {
      for (const [a, b, w] of edges) {
        if (dist[a] + w < dist[b]) dist[b] = dist[a] + w;
        if (dist[b] + w < dist[a]) dist[a] = dist[b] + w;
      }
    }
    const close = [];
    for (let j = 0; j < n; j++) {
      if (j !== src && dist[j] <= distanceThreshold) close.push(j);
    }
    const count = close.length;
    if (count <= bestCount) {
      bestCity = src;
      bestCount = count;
    }
  }
  return bestCity;
}
