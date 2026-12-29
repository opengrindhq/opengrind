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
    const next = new Map();
    for (const [g, count] of running) {
      const h = gcd(g, x);
      next.set(h, (next.get(h) || 0) + count);
    }
    next.set(x, (next.get(x) || 0) + 1);
    const hits = next.get(k) || 0;
    total += hits;
    running = next;
  }
  return total;
}
