function countTilings(n) {
  const MOD = 1000000007;
  // The counts for the two widths before `width`. A board with no columns has one covering: no dominoes.
  let twoBack = 1;
  let oneBack = 1;
  for (let width = 2; width <= n; width++) {
    // The last column is a vertical domino (one column fewer) or ends a horizontal pair (two fewer).
    const ways = (oneBack + twoBack) % MOD;
    twoBack = oneBack;
    oneBack = ways;
  }
  return oneBack;
}
