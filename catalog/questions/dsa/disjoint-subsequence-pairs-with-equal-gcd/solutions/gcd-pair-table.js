function subsequencePairCount(nums) {
  const MOD = 1000000007;
  const top = Math.max(...nums);
  const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
  // ways[a][b] is how many splits so far give the first side GCD a and the second GCD b. 0 is an empty side.
  let ways = Array.from({ length: top + 1 }, () => new Array(top + 1).fill(0));
  ways[0][0] = 1;
  for (const x of nums) {
    const before = ways;
    ways = before.map((row) => row.slice()); // x is left out
    const withX = before.map((_, a) => gcd(a, x));
    for (let a = 0; a <= top; a++) {
      for (let b = 0; b <= top; b++) {
        const count = before[a][b];
        if (count === 0) continue;
        const newA = withX[a];
        const newB = withX[b];
        ways[newA][b] = (ways[newA][b] + count) % MOD; // x joins the first side
        ways[a][newB] = (ways[a][newB] + count) % MOD; // x joins the second side
      }
    }
  }
  let total = 0;
  for (let g = 1; g <= top; g++) total = (total + ways[g][g]) % MOD;
  return total;
}
