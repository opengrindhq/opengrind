function numberOfWays(corridor) {
  const MOD = 1000000007;
  let seats = 0, plants = 0, ways = 1;
  for (const c of corridor) {
    if (c === 'P') {
      plants++;
      continue;
    }
    if (seats > 0 && seats % 2 === 0) {
      const places = plants + 1;
      ways = (ways * places) % MOD;
    }
    seats++;
    plants = 0;
  }
  if (seats === 0 || seats % 2 === 1) return 0;
  return ways;
}
