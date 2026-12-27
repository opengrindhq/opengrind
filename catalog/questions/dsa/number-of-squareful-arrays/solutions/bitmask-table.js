function numSquarefulPerms(nums) {
  const n = nums.length;
  const isSquare = (s) => {
    const r = Math.round(Math.sqrt(s));
    return r * r === s;
  };
  const sums = nums.map((a) => nums.map((b) => a + b));
  const fits = sums.map((row) => row.map((s, j) => (isSquare(s) ? j : -1)).filter((j) => j >= 0));
  const ways = Array.from({ length: 1 << n }, () => new Array(n).fill(0));
  for (let i = 0; i < n; i++) {
    ways[1 << i][i] = 1;
  }
  for (let used = 1; used < 1 << n; used++) {
    for (let last = 0; last < n; last++) {
      const count = ways[used][last];
      if (count === 0) continue;
      for (const nxt of fits[last]) {
        if (!((used >> nxt) & 1)) {
          ways[used | (1 << nxt)][nxt] += count;
        }
      }
    }
  }
  let total = 0;
  for (let last = 0; last < n; last++) {
    total += ways[(1 << n) - 1][last];
  }
  let answer = total;
  const counts = new Map();
  for (const x of nums) {
    counts.set(x, (counts.get(x) || 0) + 1);
  }
  for (const c of counts.values()) {
    for (let f = 2; f <= c; f++) {
      answer /= f;
    }
  }
  return Math.round(answer);
}
