function maxEnergyBoost(energyDrinkA, energyDrinkB) {
  // The most energy from hour 0 to this hour, when this hour's drink is `drink`.
  function bestEnding(drink, hour) {
    const boost = drink === "A" ? energyDrinkA[hour] : energyDrinkB[hour];
    const other = drink === "A" ? "B" : "A";
    let best = boost;
    for (let back = 1; back <= 2; back++) {
      // One hour back we drank the same drink. Two hours back it was the other one.
      const pick = back === 1 ? drink : other;
      const then = hour - back;
      if (then >= 0) {
        const past = bestEnding(pick, then);
        const total = boost + past;
        best = Math.max(best, total);
      }
    }
    return best;
  }

  const last = energyDrinkA.length - 1;
  const endsA = bestEnding("A", last);
  const endsB = bestEnding("B", last);
  return Math.max(endsA, endsB);
}
