function minPaintCost(costs) {
  let [red, blue, green] = costs[0];
  for (let i = 1; i < costs.length; i++) {
    const [r, b, g] = costs[i];
    [red, blue, green] = [r + Math.min(blue, green), b + Math.min(red, green), g + Math.min(red, blue)];
  }
  return Math.min(red, blue, green);
}
