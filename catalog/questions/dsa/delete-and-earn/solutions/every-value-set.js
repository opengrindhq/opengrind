function deleteAndEarn(nums) {
  const worth = new Map(); // all copies of a kept value earn
  for (const x of nums) worth.set(x, (worth.get(x) ?? 0) + x);
  const values = [...worth.keys()].sort((a, b) => a - b);
  let best = 0;
  for (let mask = 0; mask < 2 ** values.length; mask++) {
    const chosen = values.filter((_, i) => (mask >> i) & 1);
    const total = chosen.reduce((sum, v) => sum + worth.get(v), 0);
    // Two chosen values one apart would delete each other.
    const clash = chosen.some((v, i) => i > 0 && v - chosen[i - 1] === 1);
    if (clash) continue;
    best = Math.max(best, total);
  }
  return best;
}
