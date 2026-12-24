function maxPerformance(n, speed, efficiency, k) {
  const workers = [];
  for (let i = 0; i < n; i++) {
    workers.push([efficiency[i], speed[i]]);
  }
  workers.sort((a, b) => b[0] - a[0]);

  let best = 0n;
  const seenSpeeds = [];

  for (const [eff, spd] of workers) {
    seenSpeeds.push(spd);
    // Sort every speed seen so far again, only to find the k largest.
    const ranked = [...seenSpeeds].sort((a, b) => b - a);
    let speedSum = 0;
    for (const s of ranked.slice(0, k)) {
      speedSum += s;
    }
    // The product can pass 2^53, so it needs a BigInt.
    const performance = BigInt(speedSum) * BigInt(eff);
    if (performance > best) {
      best = performance;
    }
  }

  return Number(best % 1000000007n);
}
