function maxEnergyBoost(energyDrinkA, energyDrinkB) {
  // The most energy from hour 0 to this hour, when this hour's drink is `drink`.
  function bestEnding(drink, hour) {
    const boost = drink === "A" ? energyDrinkA[hour] : energyDrinkB[hour];
    const other = drink === "A" ? "B" : "A";
    let before = 0;
    for (let back = 1; back <= 2; back++) {
      // One hour back we drank the same drink. Two hours back it was the other one.
      const earlier = back === 1 ? drink : other;
      if (hour >= back) {
        before = Math.max(before, bestEnding(earlier, hour - back));
      }
    }
    const total = boost + before;
    return total;
  }

  const last = energyDrinkA.length - 1;
  return Math.max(bestEnding("A", last), bestEnding("B", last));
}
