function countPairsByDistance(n, x, y) {
  const streets = Array.from({ length: n + 1 }, () => []);
  for (let house = 1; house < n; house++) {
    streets[house].push(house + 1);
    streets[house + 1].push(house);
  }
  streets[x].push(y);
  streets[y].push(x);
  const counts = new Array(n).fill(0);
  for (let start = 1; start <= n; start++) {
    const dist = new Array(n + 1).fill(-1);
    dist[start] = 0;
    const queue = [start];
    for (const house of queue) {
      for (const other of streets[house]) {
        if (dist[other] < 0) {
          dist[other] = dist[house] + 1;
          counts[dist[other] - 1]++;
          queue.push(other);
        }
      }
    }
  }
  return counts;
}
