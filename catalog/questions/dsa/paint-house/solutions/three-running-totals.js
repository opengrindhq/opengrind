function minPaintCost(costs) {
  // The least total so far with the current house in each colour.
  let [red, blue, green] = costs[0];
  for (let i = 1; i < costs.length; i++) {
    // Work out all three before replacing any: each one reads the old totals.
    let smaller = Math.min(blue, green);
    const newRed = costs[i][0] + smaller;
    smaller = Math.min(red, green);
    const newBlue = costs[i][1] + smaller;
    smaller = Math.min(red, blue);
    const newGreen = costs[i][2] + smaller;
    [red, blue, green] = [newRed, newBlue, newGreen];
  }
  const cheapest = Math.min(red, blue, green);
  return cheapest;
}
