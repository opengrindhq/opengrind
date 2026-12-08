/**
 * @param {number} n
 * @param {number[]} cuts
 * @return {number}
 */
function minCost(n, cuts) {
  const points = [0, ...cuts, n].sort((a, b) => a - b);
  const m = points.length;
  // cost[i][j]: least cost of making every cut strictly between points i and j
  const cost = Array.from({ length: m }, () => new Array(m).fill(0));
  for (let length = 2; length < m; length++) {
    for (let i = 0; i + length < m; i++) {
      const j = i + length;
      let cheapestInner = Infinity;
      for (let k = i + 1; k < j; k++) {
        cheapestInner = Math.min(cheapestInner, cost[i][k] + cost[k][j]);
      }
      cost[i][j] = cheapestInner + points[j] - points[i];
    }
  }
  return cost[0][m - 1];
}
