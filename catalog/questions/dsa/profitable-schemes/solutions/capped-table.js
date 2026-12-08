function profitableSchemes(n, minProfit, group, profit) {
  const MOD = 1000000007;
  const ways = [];
  for (let j = 0; j <= n; j++) {
    const row = new Array(minProfit + 1).fill(0);
    row[0] = 1;
    ways.push(row);
  }
  for (let i = 0; i < group.length; i++) {
    const g = group[i], p = profit[i];
    for (let j = n; j >= g; j--)
      for (let k = minProfit; k >= 0; k--)
        ways[j][k] = (ways[j][k] + ways[j - g][Math.max(0, k - p)]) % MOD;
  }
  return ways[n][minProfit];
}
