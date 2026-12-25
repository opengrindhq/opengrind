function profitableSchemes(n, minProfit, group, profit) {
  const MOD = 1000000007;
  const k = group.length;
  let count = 0;
  // Bit i of mask says whether crime i is in the set.
  for (let mask = 0; mask < 2 ** k; mask++) {
    const chosen = [];
    for (let i = 0; i < k; i++)
      if (Math.floor(mask / 2 ** i) % 2 === 1) chosen.push(i);
    let members = 0, earned = 0;
    for (const i of chosen) {
      members += group[i];
      earned += profit[i];
    }
    if (members <= n && earned >= minProfit) count++;
  }
  return count % MOD;
}
