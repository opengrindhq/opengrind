function findTheCity(n, edges, distanceThreshold) {
  const INF = Infinity;
  const dist = Array.from({ length: n }, (_, i) =>
    Array.from({ length: n }, (_, j) => (i === j ? 0 : INF))
  );
  for (const [a, b, w] of edges) {
    dist[a][b] = Math.min(dist[a][b], w);
    dist[b][a] = Math.min(dist[b][a], w);
  }
  // Let each city in turn be a stop, and keep any shorter trip it gives.
  for (let k = 0; k < n; k++) {
    for (let i = 0; i < n; i++) {
      for (let j = 0; j < n; j++) {
        if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];
      }
    }
  }
  let bestCity = -1;
  let bestCount = Infinity;
  for (let i = 0; i < n; i++) {
    let count = 0;
    for (let j = 0; j < n; j++) {
      if (j !== i && dist[i][j] <= distanceThreshold) count++;
    }
    if (count <= bestCount) {
      bestCity = i;
      bestCount = count;
    }
  }
  return bestCity;
}
