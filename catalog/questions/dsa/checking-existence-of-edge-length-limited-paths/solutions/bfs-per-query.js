/**
 * @param {number} n
 * @param {number[][]} edgeList
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function distanceLimitedPathsExist(n, edgeList, queries) {
  const graph = Array.from({ length: n }, () => []);
  for (const [u, v, dist] of edgeList) {
    graph[u].push([v, dist]);
    graph[v].push([u, dist]);
  }
  const answer = [];
  for (const [p, q, limit] of queries) {
    const seen = new Array(n).fill(false);
    seen[p] = true;
    const waiting = [p];
    let found = false;
    // The next node to visit is at `head`, so no item is ever shifted out.
    for (let head = 0; head < waiting.length; head++) {
      const node = waiting[head];
      if (node === q) {
        found = true;
        break;
      }
      for (const [nxt, dist] of graph[node]) {
        if (dist < limit && !seen[nxt]) {
          seen[nxt] = true;
          waiting.push(nxt);
        }
      }
    }
    answer.push(found);
  }
  return answer;
}
