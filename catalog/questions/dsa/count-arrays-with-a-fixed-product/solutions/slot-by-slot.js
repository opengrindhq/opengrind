const MOD = 1000000007;

function waysToFillArray(queries) {
  const answers = [];
  for (const [n, k] of queries) {
    const divisors = [];
    let counts = new Map();
    for (let d = 1; d <= k; d++) {
      if (k % d === 0) {
        divisors.push(d);
        counts.set(d, 1); // one slot: it must hold the product itself
      }
    }
    for (let slots = 2; slots <= n; slots++) {
      const newCounts = new Map();
      for (const product of divisors) {
        let total = 0;
        for (const last of divisors) {
          // The newest slot holds last, so the other slots multiply to left.
          if (product % last === 0) {
            const left = product / last;
            total += counts.get(left);
          }
        }
        newCounts.set(product, total % MOD);
      }
      counts = newCounts;
    }
    answers.push(counts.get(k));
  }
  return answers;
}
