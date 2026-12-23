const INF = Infinity;

// The table before any stops: 0 to itself, a road's length both ways, INF for the rest.
function roadLengths(n, edges) {
  const table = Array.from({ length: n }, () => Array(n).fill(INF));
  for (let i = 0; i < n; i++) table[i][i] = 0;
  for (const [a, b, w] of edges) {
    table[a][b] = w;
    table[b][a] = w;
  }
  return table;
}

function findTheCity(n, edges, distanceThreshold) {
  const dist = roadLengths(n, edges);
  // Let each city in turn be a stop, and keep any shorter trip it gives.
  for (let k = 0; k < n; k++) {
    for (let i = 0; i < n; i++) {
      if (dist[i][k] === INF) continue;
      for (let j = 0; j < n; j++) {
        const through = dist[i][k] + dist[k][j];
        if (through < dist[i][j]) dist[i][j] = through;
      }
    }
  }
  let bestCity = -1;
  let bestCount = n;
  for (let i = 0; i < n; i++) {
    const close = [];
    for (let j = 0; j < n; j++) {
      if (j !== i && dist[i][j] <= distanceThreshold) close.push(j);
    }
    const count = close.length;
    if (count <= bestCount) {
      bestCity = i;
      bestCount = count;
    }
  }
  return bestCity;
}
