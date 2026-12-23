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
  for (let gap = 2; gap < m; gap++) {
    for (let i = 0; i + gap < m; i++) {
      const j = i + gap;
      const piece = points[j] - points[i];
      let cheapest = Infinity;
      for (let k = i + 1; k < j; k++) {  // the cut made first in this piece
        const left = cost[i][k];
        const right = cost[k][j];
        const total = piece + left + right;
        if (total < cheapest) {
          cheapest = total;
        }
      }
      cost[i][j] = cheapest;
    }
  }
  return cost[0][m - 1];
}
