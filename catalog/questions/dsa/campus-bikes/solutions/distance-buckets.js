function assignBikes(workers, bikes) {
  const n = workers.length, m = bikes.length;
  // Pairs grouped by Manhattan distance. Inside a group they stay in worker-then-bike order.
  const groups = [];
  for (let i = 0; i < n; i++) {
    for (let j = 0; j < m; j++) {
      const across = Math.abs(workers[i][0] - bikes[j][0]);
      const up = Math.abs(workers[i][1] - bikes[j][1]);
      const distance = across + up;
      while (groups.length <= distance) groups.push([]);
      groups[distance].push([i, j]);
    }
  }
  const answer = new Array(n).fill(-1);
  const used = new Array(m).fill(false);
  let left = n;
  for (let d = 0; d < groups.length; d++) {
    for (const [worker, bike] of groups[d]) {
      const workerFree = answer[worker] === -1;
      const bikeFree = !used[bike];
      if (workerFree && bikeFree) {
        answer[worker] = bike;
        used[bike] = true;
        left--;
      }
    }
    if (left === 0) break;
  }
  return answer;
}
