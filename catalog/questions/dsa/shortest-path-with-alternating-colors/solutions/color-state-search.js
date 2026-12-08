/**
 * @param {number} n
 * @param {number[][]} redEdges
 * @param {number[][]} blueEdges
 * @return {number[]}
 */
function shortestAlternatingPaths(n, redEdges, blueEdges) {
  // out[c][v]: the nodes reached from v by an edge of color c (0 red, 1 blue)
  const out = [Array.from({ length: n }, () => []), Array.from({ length: n }, () => [])];
  for (const [a, b] of redEdges) out[0][a].push(b);
  for (const [a, b] of blueEdges) out[1][a].push(b);

  // dist[c][v]: fewest edges to reach v when the next edge must have color c
  const dist = [new Array(n).fill(-1), new Array(n).fill(-1)];
  const queue = [];
  for (let c = 0; c < 2; c++) {
    dist[c][0] = 0;
    queue.push([0, c]);
  }
  for (let head = 0; head < queue.length; head++) {
    const [v, need] = queue[head];
    const other = 1 - need;
    for (const w of out[need][v]) {
      if (dist[other][w] === -1) {
        dist[other][w] = dist[need][v] + 1;
        queue.push([w, other]);
      }
    }
  }

  const answer = [];
  for (let x = 0; x < n; x++) {
    let best = -1;
    for (let c = 0; c < 2; c++) {
      if (dist[c][x] !== -1 && (best === -1 || dist[c][x] < best)) best = dist[c][x];
    }
    answer.push(best);
  }
  return answer;
}
