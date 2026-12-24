function mctFromLeafValues(arr) {
  const n = arr.length;
  // largest[i][j]: the largest leaf at positions i through j.
  const largest = Array.from({ length: n }, () => new Array(n).fill(0));
  for (let i = 0; i < n; i++) {
    let top = 0;
    for (let j = i; j < n; j++) {
      top = Math.max(top, arr[j]);
      largest[i][j] = top;
    }
  }
  // best[i][j]: the cheapest tree over the same leaves. One leaf alone costs 0.
  const best = Array.from({ length: n }, () => new Array(n).fill(0));
  for (let length = 2; length <= n; length++) {
    for (let i = 0; i + length <= n; i++) {
      const j = i + length - 1;
      let cheapest = Infinity;
      for (let k = i; k < j; k++) {
        // The last join puts leaves i to k on the left and k + 1 to j on the right.
        const before = best[i][k];
        const after = best[k + 1][j];
        const left = largest[i][k];
        const right = largest[k + 1][j];
        const join = left * right;
        const total = before + after + join;
        cheapest = Math.min(cheapest, total);
      }
      best[i][j] = cheapest;
    }
  }
  return best[0][n - 1];
}
