function profitableSchemes(n, minProfit, group, profit) {
  const MOD = 1000000007;
  // ways[j][k]: sets of the crimes so far that need at most j members and earn at least k.
  // Before any crime there is only the empty set, which earns 0.
  const ways = [];
  for (let j = 0; j <= n; j++) {
    const row = new Array(minProfit + 1).fill(0);
    row[0] = 1;
    ways.push(row);
  }
  for (let i = 0; i < group.length; i++) {
    const g = group[i], p = profit[i];
    // Going down in j: row j - g has not been changed for this crime yet, so no set takes it twice.
    for (let j = n; j >= g; j--) {
      const left = j - g;
      const leave = ways[j];
      // Once this crime is taken, the rest must earn k - p. Below 0 there is nothing more to earn.
      const take = leave.map((_, k) => ways[left][Math.max(0, k - p)]);
      ways[j] = leave.map((count, k) => (count + take[k]) % MOD);
    }
  }
  return ways[n][minProfit];
}
