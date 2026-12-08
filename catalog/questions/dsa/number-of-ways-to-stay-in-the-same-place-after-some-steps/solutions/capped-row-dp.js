function numWays(steps, arrLen) {
  const MOD = 1000000007;
  const cells = Math.min(arrLen, Math.floor(steps / 2) + 1);
  let ways = new Array(cells).fill(0);
  ways[0] = 1;
  for (let s = 0; s < steps; s++) {
    const nxt = new Array(cells).fill(0);
    for (let pos = 0; pos < cells; pos++) {
      const c = ways[pos];
      if (c === 0) continue;
      nxt[pos] = (nxt[pos] + c) % MOD;
      if (pos > 0) nxt[pos - 1] = (nxt[pos - 1] + c) % MOD;
      if (pos + 1 < cells) nxt[pos + 1] = (nxt[pos + 1] + c) % MOD;
    }
    ways = nxt;
  }
  return ways[0];
}
