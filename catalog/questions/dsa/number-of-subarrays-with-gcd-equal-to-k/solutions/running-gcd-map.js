function countSubarraysWithGcd(nums, k) {
  const gcd = (a, b) => {
    while (b !== 0) {
      [a, b] = [b, a % b];
    }
    return a;
  };
  let running = new Map();
  let total = 0;
  for (const x of nums) {
    const nxt = new Map();
    for (const [g, count] of running) {
      const h = gcd(g, x);
      nxt.set(h, (nxt.get(h) || 0) + count);
    }
    nxt.set(x, (nxt.get(x) || 0) + 1);
    const hits = nxt.get(k) || 0;
    total += hits;
    running = nxt;
  }
  return total;
}
