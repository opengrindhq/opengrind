function canDistribute(nums, quantity) {
  const count = new Map();
  for (const x of nums) {
    count.set(x, (count.get(x) || 0) + 1);
  }
  const m = quantity.length;
  const full = 1 << m;
  const need = new Array(full).fill(0);
  for (let mask = 1; mask < full; mask++) {
    const low = mask & -mask;
    const i = 31 - Math.clz32(low);
    need[mask] = need[mask ^ low] + quantity[i];
  }
  let served = new Array(full).fill(false);
  served[0] = true;
  for (const have of count.values()) {
    const grown = served.slice();
    for (let mask = 1; mask < full; mask++) {
      if (grown[mask]) {
        continue;
      }
      for (let sub = mask; sub > 0; sub = (sub - 1) & mask) {
        const rest = mask ^ sub;
        if (need[sub] <= have && served[rest]) {
          grown[mask] = true;
          break;
        }
      }
    }
    served = grown;
  }
  return served[full - 1];
}
