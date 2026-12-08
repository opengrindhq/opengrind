function maxEnergyBoost(energyDrinkA, energyDrinkB) {
  const n = energyDrinkA.length;
  const endsA = new Array(n).fill(0);
  const endsB = new Array(n).fill(0);
  for (let i = 0; i < n; i++) {
    const stayA = i >= 1 ? endsA[i - 1] : 0;
    const switchA = i >= 2 ? endsB[i - 2] : 0;
    endsA[i] = energyDrinkA[i] + Math.max(stayA, switchA);
    const stayB = i >= 1 ? endsB[i - 1] : 0;
    const switchB = i >= 2 ? endsA[i - 2] : 0;
    endsB[i] = energyDrinkB[i] + Math.max(stayB, switchB);
  }
  return Math.max(endsA[n - 1], endsB[n - 1]);
}
