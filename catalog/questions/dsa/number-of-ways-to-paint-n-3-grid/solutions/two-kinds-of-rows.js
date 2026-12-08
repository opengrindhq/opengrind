function numOfWays(n) {
  const MOD = 1000000007;
  // Counts for one row: rows of two colors (like R Y R) and rows of three colors (like R Y G).
  let two = 6, three = 6;
  for (let i = 1; i < n; i++) {
    const nextTwo = (3 * two + 2 * three) % MOD;
    const nextThree = (2 * two + 2 * three) % MOD;
    two = nextTwo;
    three = nextThree;
  }
  return (two + three) % MOD;
}
