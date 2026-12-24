function numRollsToTarget(n, k, target) {
  const MOD = 1000000007;

  function ways(diceLeft, remaining) {
    if (diceLeft === 0) {
      return remaining === 0 ? 1 : 0;
    }
    let total = 0;
    for (let face = 1; face <= k; face++) {
      if (face > remaining) {
        break;
      }
      total += ways(diceLeft - 1, remaining - face);
    }
    return total % MOD;
  }

  return ways(n, target);
}
