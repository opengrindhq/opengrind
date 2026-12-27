function stoneGameVii(stones) {
  const n = stones.length;
  // prefix[i] is the total of the first i stones.
  const prefix = new Array(n + 1).fill(0);
  for (let k = 0; k < n; k++) prefix[k + 1] = prefix[k] + stones[k];
  // gap[i] is the best gap on the stretch that starts at i, for the length filled last. One stone alone gives 0.
  let gap = new Array(n).fill(0);
  for (let length = 2; length <= n; length++) {
    const filled = new Array(n - length + 1).fill(0);
    for (let i = 0; i + length <= n; i++) {
      const j = i + length - 1;
      // A turn scores what is left of the stretch. Then the other player moves first on that.
      const scoreLeft = prefix[j + 1] - prefix[i + 1];
      const scoreRight = prefix[j] - prefix[i];
      const afterLeft = gap[i + 1];
      const afterRight = gap[i];
      const takeLeft = scoreLeft - afterLeft;
      const takeRight = scoreRight - afterRight;
      filled[i] = Math.max(takeLeft, takeRight);
    }
    gap = filled;
  }
  return gap[0];
}
