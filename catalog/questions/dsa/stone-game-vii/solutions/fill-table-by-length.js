function stoneGameVii(stones) {
  const n = stones.length;
  const prefix = new Array(n + 1).fill(0);
  for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stones[i];
  let gap = new Array(n).fill(0);
  for (let length = 2; length <= n; length++) {
    const filled = new Array(n - length + 1).fill(0);
    for (let i = 0; i + length <= n; i++) {
      const j = i + length - 1;
      const takeLeft = (prefix[j + 1] - prefix[i + 1]) - gap[i + 1];
      const takeRight = (prefix[j] - prefix[i]) - gap[i];
      filled[i] = Math.max(takeLeft, takeRight);
    }
    gap = filled;
  }
  return gap[0];
}
