function numOfWays(n) {
  const MOD = 1000000007;
  // Paintings so far, counted by their last row: two colors (like R Y R) or three colors (like R Y G).
  let two = 6, three = 6;
  for (let row = 2; row <= n; row++) {
    // Both new counts are worked out from the old ones before either is replaced.
    const nextTwo = (3 * two + 2 * three) % MOD;
    const nextThree = (2 * two + 2 * three) % MOD;
    two = nextTwo;
    three = nextThree;
  }
  const total = (two + three) % MOD;
  return total;
}
