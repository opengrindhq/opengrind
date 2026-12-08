function assignBikes(workers, bikes) {
  const n = workers.length, m = bikes.length;
  // Pairs grouped by Manhattan distance. Inside a group they stay in worker-then-bike order.
  const groups = Array.from({ length: 2000 }, () => []);
  for (let i = 0; i < n; i++) {
    for (let j = 0; j < m; j++) {
      const d = Math.abs(workers[i][0] - bikes[j][0]) + Math.abs(workers[i][1] - bikes[j][1]);
      groups[d].push([i, j]);
    }
  }
  const answer = new Array(n).fill(-1);
  const used = new Array(m).fill(false);
  let left = n;
  for (const group of groups) {
    for (const [i, j] of group) {
      if (answer[i] === -1 && !used[j]) {
        answer[i] = j;
        used[j] = true;
        left--;
      }
    }
    if (left === 0) break;
  }
  return answer;
}
